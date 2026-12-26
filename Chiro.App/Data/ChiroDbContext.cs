using Chiro.App.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NetTopologySuite.Geometries;
using NetTopologySuite.IO;
using System.Runtime.CompilerServices;

namespace Chiro.App.Data;

public class ChiroDbContext : DbContext
{
    /// <summary>
    /// EPSG:2154 (Lambert 93). Every geometry in this database uses it,
    /// so distances and buffers are plain metres.
    /// </summary>
    public const int Srid = 2154;

    private readonly string _connectionString;

    public ChiroDbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public DbSet<EcologicalZone> EcologicalZones { get; set; }
    public DbSet<Taxon> Taxons { get; set; }
    public DbSet<TaxonStatus> TaxonStatuses { get; set; }
    public DbSet<ZoneSpecies> ZoneSpecies { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite(_connectionString);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Taxon: CdNom is a unique business key, not the PK
        modelBuilder.Entity<Taxon>(entity =>
        {
            entity.HasIndex(t => t.CdNom).IsUnique();
        });

        modelBuilder.Entity<EcologicalZone>(entity =>
        {
            entity.HasIndex(z => z.Code);

            // Geometries are stored as plain WKB blobs. SQLite has no spatial
            // type and we deliberately do not depend on SpatiaLite: all spatial
            // predicates run in-process through NetTopologySuite.
            entity.Property(z => z.Geometry)
                .HasConversion(
                    new ValueConverter<Geometry, byte[]>(
                        g => WriteWkb(g),
                        b => ReadWkb(b)),
                    // Change detection compares by reference on purpose. The default
                    // comparer would call Geometry.Equals, i.e. EqualsTopologically,
                    // which is expensive on 32 000 polygons and throws
                    // TopologyException outright on self-intersecting source data.
                    // Nothing in this app mutates a geometry in place: zones are
                    // rebuilt from scratch by DataImportService.
                    new ValueComparer<Geometry>(
                        (a, b) => ReferenceEquals(a, b),
                        g => RuntimeHelpers.GetHashCode(g),
                        g => g))
                .HasColumnType("BLOB");

            // Covers the bounding-box prefilter in SpatialQueryService.
            // MinX/MaxY lead because they are the most selective on a west-east,
            // north-south spread of French zones.
            entity.HasIndex(z => new { z.MinX, z.MaxX, z.MinY, z.MaxY });
        });

        // ZoneSpecies: composite PK (not inferable by convention)
        modelBuilder.Entity<ZoneSpecies>(entity =>
        {
            entity.HasKey(zs => new { zs.EcologicalZoneId, zs.TaxonId });
        });
    }

    public override int SaveChanges()
    {
        SyncBoundingBoxes();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        SyncBoundingBoxes();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    /// <summary>
    /// Derives the bounding box of every added or modified zone from its geometry,
    /// so the prefilter columns can never drift out of sync with the geometry itself.
    /// </summary>
    private void SyncBoundingBoxes()
    {
        foreach (var entry in ChangeTracker.Entries<EcologicalZone>())
        {
            if (entry.State != EntityState.Added && entry.State != EntityState.Modified)
                continue;

            var envelope = entry.Entity.Geometry.EnvelopeInternal;
            entry.Entity.MinX = envelope.MinX;
            entry.Entity.MinY = envelope.MinY;
            entry.Entity.MaxX = envelope.MaxX;
            entry.Entity.MaxY = envelope.MaxY;
        }
    }

    private static byte[] WriteWkb(Geometry geometry) =>
        new WKBWriter().Write(geometry);

    /// <summary>
    /// Reads a geometry back and restamps the SRID, which plain WKB does not carry.
    /// Without this, NetTopologySuite operations between a zone and a project
    /// perimeter would compare SRID 0 against SRID 2154.
    /// </summary>
    private static Geometry ReadWkb(byte[] wkb)
    {
        var geometry = new WKBReader().Read(wkb);
        geometry.SRID = Srid;
        return geometry;
    }
}
