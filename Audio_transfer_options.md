# Large audio transfers: hosting options and implications

Working note, 2026-12-28. It feeds the Master plan (rewrite of `Spec_v2.md`) and records the reasoning behind the storage and hosting choice. Nothing here is decided yet; the open decisions are listed at the end.

## The question

The portal can run on a rented EU server. But clients must be able to upload (and occasionally download) large audio deposits, and the recordings are analysed at the bureau's home office. Does the portal therefore need a connection to the NAS, and does that mean storing the data twice?

Short answer: the portal needs to *control* the transfers, not *carry* them. The bytes can take a different path from the web application. Whether data is duplicated depends on that path, and where it is duplicated, the copy can be temporary by design.

## Facts taken from the spec

- A standard study produces 50 to 200 GB of audio, large ones exceed 500 GB, rarely 1 TB.
- Recordings are short (5 to 15 seconds, under a minute), so a deposit is thousands to tens of thousands of small files, not a few big ones.
- Client audio is kept during the study and deleted 3 months after it ends.
- Analysis happens locally (SD, SSD, Kaleidoscope, Sonochiro, HDD, Batsound), so client audio must end up on the bureau's local storage whatever the upload path.
- Today, clients send a physical hard drive.
- The bureau has a consumer Orange fibre line with a dynamic IP, tolerates a few hours of downtime per year, and has local IT support.
- Some studies require reinforced confidentiality, for which the spec already foresees offline storage.
- The spec defines three deposit classes: light (documents, a few GB at most), audio (tens to hundreds of GB), exceptional (over 300 GB, different rules allowed).

## The constraint that decides most of it

The client's upload speed is the bottleneck, not the bureau's line. Theoretical best case, no overhead:

| Client upload speed | 100 GB | 1 TB |
| --- | --- | --- |
| 20 Mb/s | about 11 h | about 4.6 days |
| 100 Mb/s | about 2.2 h | about 22 h |
| 500 Mb/s | about 27 min | about 4.4 h |

Consequences that hold for every option below:

1. Uploads must be chunked and resumable. A browser tab will not stay open and connected for 11 hours without an interruption.
2. The deposit needs a manifest (file list, sizes, checksums) so completeness can be verified at the end, and so a resumed session knows what is left.
3. Many small files means per-file overhead matters: uploads must run several files in parallel.
4. Above some size, shipping a disk is faster than the network. With a 20 Mb/s uplink that threshold is low; the spec's 300 GB limit for "exceptional" deposits is a reasonable default.

Current Orange consumer fibre offers advertise several hundred Mb/s upstream ("up to" 700 or 800 Mb/s on the offers listed in December 2026). The bureau's actual plan and real throughput are unknown and should be measured before choosing option 1.

## Options for the audio path

### Option 1: straight to the NAS

The portal authenticates the client and issues a time-limited, study-scoped upload token. The browser then sends the files to an upload service running on the NAS.

The NAS must be reachable from the internet, in one of three ways:

- Port forwarding on the Livebox plus dynamic DNS. Simplest, but the home IP is public and a service at home faces the internet directly. Whether the line has a public IPv4 address needs checking.
- A WireGuard tunnel from the NAS to the rented server, which relays the traffic. The home network stays hidden, but every byte crosses the rented server, so its bandwidth and traffic quota become the limit.
- A third-party tunnel. Cloudflare caps request bodies at 100 MB on the free plan; chunked uploads stay under it. I did not confirm that the cap applies to tunnels specifically.

No duplication and no storage rent. The cost is an internet-facing service at home (patching, monitoring, attack surface), and client uploads depend on the home line and power. Several clients uploading at once share that line.

### Option 2: EU object storage as a transit buffer, the NAS pulls

The browser uploads directly to a bucket in EU object storage using signed, expiring links issued by the portal (S3 multipart or the tus protocol). An agent on the NAS (rclone or a small service) polls for completed deposits, downloads them, verifies checksums against the manifest, marks the deposit as received in the portal, and the buffer copy is deleted. A bucket lifecycle rule deletes anything older than N days as a safety net.

The NAS only makes outgoing connections, so the home network is never exposed. Client uploads do not depend on the home line: if it is down, the NAS catches up later. Concurrent clients do not compete.

Costs and caveats:

- Data sits with a third party for a few days. It is encrypted in transit and at rest by the provider. End-to-end encryption (encrypting in the browser before upload) is possible but adds real development effort; I would not include it at first.
- A small variable fee. Storage is roughly 7 to 16 EUR per TB per month, so 200 GB staged for a week costs well under 1 EUR.
- Egress can cost more than storage for this usage pattern. Backblaze B2 gives free egress up to 3 times the *average* monthly stored volume and bills 0.01 USD per GB beyond. A transit buffer stores data briefly and downloads all of it, so it exceeds that allowance: pulling 1 TB could cost up to about 10 USD. Still small, but the provider's egress terms must be read before choosing.
- Provider jurisdiction matters for RGPD and for client confidentiality clauses. Backblaze is a US company. Scaleway and OVH are French. I would default to a French or EU-owned provider and accept a higher price per TB.

Price sources were secondary for Scaleway (one unverified comparison site gave about 16 EUR per TB per month, and I found no reliable egress figure). Check the provider's own pricing page before committing.

### Option 3: a large disk on the rented server

The server itself stores the deposits. Technically the simplest, but rented disk space at the terabyte scale is expensive compared with object storage, and the transfer to the NAS is still needed. Dominated by option 2; kept here only for completeness.

### Option 4: outside the platform

The client ships a disk, or uses a one-off transfer, as today. The portal only records the deposit: study, date received, volume, retention deadline, deletion date. No transfer infrastructure at all.

This is the right path for exceptional deposits over 300 GB and for reinforced-confidentiality studies. It is also the fallback if the transfer pipeline slips out of the schedule.

## Comparison

| | 1. Straight to NAS | 2. Cloud buffer, NAS pulls | 4. Outside the platform |
| --- | --- | --- | --- |
| Duplication | None | Temporary (days), automatic deletion | None |
| Home network exposed | Yes, or relayed through the server | No | No |
| Depends on home line and power | Yes | No (NAS catches up) | No |
| Several clients at once | Share the home line | Independent | Manual |
| Third party holds the data | No | Yes, briefly | No (carrier only) |
| Recurring cost | None | Small, variable | Postage |
| Operational burden on the bureau | Highest (exposed service to maintain) | Low | Manual handling per deposit |
| Development effort | Upload service on NAS, tunnel, resumable upload | Signed links, resumable upload, NAS agent | Deposit tracking form only |

## On duplication

The rule I would apply is one source of truth per kind of data.

- **Client audio:** the NAS holds the working copy. In option 2 the cloud copy is a staging area that is deleted once the NAS confirms reception. It is not a second home for the data.
- **Light documents** (reports, maps, spreadsheets shared with clients): the platform's storage is the reference for what is shared. Only the shared subset lives there; the bureau's working "Projets" folder stays on the NAS or PC. A nightly pull of the platform's documents to the NAS gives the bureau a local copy that doubles as a backup. This duplication is deliberate and small (a few GB per study at most).
- **Returns to clients** (rarer): the NAS agent pushes the requested recordings to the buffer and the client gets an expiring download link. Same mechanism in reverse.
- **The bureau's own archive** (27.5 TB, 10-year retention) never goes through the platform. It is covered by the storage study (hybrid NAS, 3-2-1 backups, FLAC archiving) and is a separate track.

## Recommendation

Option 2 for standard studies, option 4 kept for deposits over 300 GB and for reinforced-confidentiality studies. Portal and database on a rented EU server, shared documents and the audio buffer in EU object storage, NAS private with outgoing connections only.

Confidence: medium to high. It rests on these assumptions:

1. Clients accept that ordinary study data transits, encrypted, through an EU provider for a few days. If not, option 1 with a WireGuard relay is the fallback.
2. Most clients have at least 20 to 50 Mb/s upstream. If typical uplinks are slower, the network path is impractical for audio and option 4 stays the norm.
3. The NAS exists. Until the storage track delivers it, the agent can run on the Windows laptop, with the constraint that deposits arrive only when it is on.

Reasons for preferring option 2 over option 1: the bureau is a one-person structure without an on-site administrator, so not exposing a home service removes the largest security and maintenance risk; and client-facing availability should not depend on a consumer line.

## Effect on the development plan

The audio pipeline is not one of the three mandatory modules (accounts and rights, studies and documents, geographic tool). My rough estimate is 6 to 10 of the 40 days for resumable upload, manifest and checksums, the NAS agent, retention automation and tests. I would plan it as a phase after the mandatory modules, with option 4 (tracked, transferred outside) as the day-one behaviour. That way the portal is complete without it, and the pipeline replaces the manual path when it is ready.

The data model should be designed for it from the start: a deposit entity with a class (light, audio, exceptional), a transfer mode (platform, buffer, physical), a state (announced, uploading, received, verified, deleted), a manifest, and retention dates. Adding the pipeline later then changes the transfer, not the model.

## Open decisions

1. Audio path: option 2 as recommended, option 1, or option 4 only.
2. Object storage provider, after reading current storage and egress prices on the providers' own pages.
3. Whether reinforced-confidentiality studies are entirely excluded from the platform's storage, or only their audio.
4. Whether the NAS purchase (storage study) is confirmed and on what timeline, since options 1 and 2 both assume it.
5. Real upstream throughput of the bureau's line, and a rough idea of typical client uplinks.

## Sources

Checked on 2026-12-27.

- [Orange fibre offers](https://boutique.orange.fr/internet/offres-fibre/livebox-fibre)
- [Backblaze B2 pricing](https://backblaze.com/cloud-storage/pricing)
- [Scaleway storage pricing](https://www.scaleway.com/en/pricing/storage/)
- [Object storage pricing comparison 2026](https://hackceleration.com/labs/pricing-index/object-storage-pricing) (secondary source)
- [Cloudflare request body limits](https://developers.cloudflare.com/workers/platform/limits)
- Internal: `Etude_Architecture_Stockage_Chiropterologie.docx`, `Spec_v2.md`
