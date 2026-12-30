# ChiroApp : plan directeur

Version 1 du 30 décembre 2026. Ce document remplace la spécification v2, dont le texte d'origine (énoncé, état des lieux, questions et réponses du bureau d'études) est conservé tel quel dans `Spec_v2_source.md`. La réflexion détaillée sur le transfert des enregistrements audio est dans `Audio_transfer_options.md`.

Il fixe trois choses : ce que l'application doit faire, avec quels choix techniques et d'architecture, et dans quel ordre le construire. Les estimations de charge sont des ordres de grandeur à plus ou moins 30 %. Les faits vérifiés, les hypothèses et les points encore ouverts sont distingués, et les hypothèses sont regroupées en section 9.

## 1. Vision et périmètre

### 1.1 Enjeu

ChiroApp outille un bureau d'études naturaliste (une personne, activité stable) dans la réalisation de ses études d'impact environnemental et dans le partage d'informations avec ses clients, maîtres d'ouvrage publics et privés. Aujourd'hui les documents circulent par mail, les enregistrements audio par disque dur, et le stockage repose sur une dizaine de disques externes sauvegardés à la main.

La solution comporte deux volets :

1. Une plateforme web sécurisée qui centralise les études et leurs documents et maîtrise finement qui peut y accéder et y déposer.
2. Des outils métier réservés au bureau d'études (outils BE) pour identifier les enjeux écologiques d'un projet.

Une piste d'infrastructure accompagne ces deux volets : stockage, sauvegarde et archivage des 28 To existants et des données à venir.

### 1.2 Acteurs

| Acteur | Description |
| --- | --- |
| Visiteur anonyme | Peut demander la création d'un compte, sous réserve de validation. |
| Utilisateur client | Membre d'une organisation. Consulte les études auxquelles il est rattaché ou invité. |
| Gestionnaire | Rôle attribué à un utilisateur client sur une organisation, une étude ou un document. Gère les documents, valide les adhésions, attribue ou retire ce rôle, invite des lecteurs. |
| Invité | Lecteur d'une étude, en lecture seule, sans appartenir à l'organisation qui l'invite. |
| Administrateur | Le responsable du bureau d'études. Gère tout, et seul utilisateur des outils BE. |

### 1.3 Ce qui change par rapport à l'existant

L'application actuelle est un outil de bureau (Photino, .NET 9, Vue 3, base SQLite embarquée de 505 Mo) qui couvre déjà l'outil géographique : import d'un périmètre, recherche des zonages dans un rayon, espèces associées, carte, export Excel. Elle n'a ni comptes, ni documents, ni serveur.

La cible est une application web unique. Les outils BE y sont portés et l'application de bureau est retirée une fois la parité atteinte. Les raisons : un seul produit à maintenir, des analyses rattachées aux études et publiables dans leur espace documentaire, des référentiels mis à jour côté serveur au lieu d'une base de 500 Mo à redistribuer, et plus de problème de packaging Windows.

Ce qui est repris de l'existant : les parseurs d'import des référentiels (ZNIEFF, Natura 2000, espaces protégés, TAXREF, BDC Statuts), la logique de recherche spatiale, l'export Excel, les composants Vue de carte et de résultats, et les jeux de tests. Ce qui est abandonné : la coquille Photino, le pont HTTP local, le stockage des géométries en WKB avec index de boîtes englobantes, remplacés par PostGIS.

### 1.4 Hors périmètre, traité en perspective

Partie publique (présentation du bureau, formulaire de contact), agent IA de relecture des rapports, dépôt Dépobio. Ces éléments sont décrits en section 3.8 sans spécification détaillée. Le site Wix actuel n'est pas réutilisable et sera supprimé.

## 2. Décisions structurantes

| Sujet | Décision | Raison principale | Statut |
| --- | --- | --- | --- |
| Forme du produit | Application web unique, outils BE inclus, bureau retiré | Un seul produit, analyses liées aux études | Décidé |
| Ambition | Mise en production réelle, pas seulement un prototype d'examen | Besoin réel du bureau | Décidé |
| Architecture applicative | API REST ASP.NET Core et SPA Vue 3 | Réutilise le code C# et Vue existant | Décidé |
| Base de données | PostgreSQL avec PostGIS | Multi-utilisateur, transactions, index spatiaux natifs | Décidé |
| Authentification | Comptes gérés par l'application, e-mail et mot de passe hachés en Argon2id, second facteur TOTP obligatoire pour l'administrateur | Aucune dépendance externe, démontre les compétences de sécurisation | Décidé |
| Hébergement du portail | Serveur loué dans l'UE, fournisseur de droit européen | RGPD, confidentialité, disponibilité indépendante du domicile | Décidé sur le principe, fournisseur à choisir |
| Transfert audio | Stockage objet UE en tampon de transit, le stockage du bureau vient chercher les dépôts | Réseau du domicile jamais exposé | Décidé |
| Dépôts de plus de 300 Go et confidentialité renforcée | Hors plateforme (disque physique), seulement suivis dans le portail | Débit des clients, exigence de stockage hors réseau | Décidé |
| Tableur de comptage | Classeur Excel généré par l'application | Le bureau et ses clients continuent à travailler dans Excel | Décidé |
| Stockage du bureau | Piste séparée. Le NAS local est le candidat principal, une option cloud reste à présenter chiffrée avant décision | Préférence du bureau pour l'investissement, mais comparaison due | Ouvert |
| Budget de 40 jours | Cadre de l'exercice, pas une limite réelle. Le plan distingue ce qui tient en 40 jours et ce qui reste jusqu'à l'achèvement | Les deux périmètres seront réalisés | Décidé |
| Langue | Documents en français, code et messages de commit en anglais | Cohérence avec le dossier CDA et avec le dépôt | Décidé |
| Calendrier | Des dates fixes existent, elles seront fournies pour la planification | | En attente |

## 3. Fonctionnalités

La colonne Périmètre indique : **A** pour les 40 jours de l'exercice, **B** pour la suite jusqu'à l'achèvement, **P** pour les perspectives non planifiées.

### 3.1 Comptes utilisateurs et droits (obligatoire)

| Id | Fonction | Acteurs | Périmètre |
| --- | --- | --- | --- |
| CPT-01 | Créer un compte en rejoignant ou en créant une organisation, avec vérification de l'adresse e-mail | Visiteur anonyme | A |
| CPT-02 | Valider ou refuser une demande d'adhésion à son organisation | Gestionnaire, Administrateur | A |
| CPT-03 | Valider ou refuser la création d'une organisation | Administrateur | A |
| CPT-04 | Créer et gérer les organisations et tous les comptes | Administrateur | A |
| CPT-05 | Gérer son compte (profil, mot de passe) | Utilisateur connecté | A |
| CPT-06 | Réinitialiser un mot de passe oublié | Utilisateur non connecté | A |
| CPT-07 | Désactiver ou supprimer un compte de son organisation | Gestionnaire, Administrateur | A |
| CPT-08 | Attribuer ou retirer le rôle de gestionnaire sur une organisation, une étude ou un document | Gestionnaire, Administrateur | A |
| CPT-09 | Inviter un lecteur sur une étude, qu'il ait déjà un compte ou non | Gestionnaire, Administrateur | A |
| CPT-10 | Second facteur TOTP, obligatoire pour l'administrateur, optionnel pour les autres | Utilisateur connecté | A |
| CPT-11 | Journal des connexions et des actions sensibles | Administrateur | A pour l'enregistrement, B pour l'écran de consultation |
| CPT-12 | Droits RGPD : suppression ou anonymisation du compte | Utilisateur connecté, Administrateur | A, export en libre-service en B |

### 3.2 Études et espace documentaire (obligatoire)

| Id | Fonction | Acteurs | Périmètre |
| --- | --- | --- | --- |
| ETU-01 | Créer, modifier, clôturer, archiver une étude et la rattacher à une organisation | Administrateur | A |
| ETU-02 | Rattacher des membres de l'organisation à une étude | Administrateur, Gestionnaire d'organisation | A |
| ETU-03 | Consulter ses études et leurs documents | Utilisateur connecté | A |
| ETU-04 | Niveau de confidentialité de l'étude : standard ou renforcée | Administrateur | A |
| DOC-01 | Ajouter, renommer un document | Gestionnaire, Administrateur | A |
| DOC-02 | Supprimer un document selon la règle de propriété | Gestionnaire, Administrateur | A |
| DOC-03 | Télécharger un document | Utilisateur connecté | A |
| DOC-04 | Historiser : déposer une nouvelle version, consulter et télécharger les versions précédentes | Gestionnaire, Administrateur | A |
| DOC-05 | Métadonnées (type de document, mots-clés, description) et filtrage | Gestionnaire, Administrateur | A, recherche plein texte en B |
| DEP-01 | Classes de dépôt (léger, audio, exceptionnel) et suivi des dépôts reçus hors plateforme | Administrateur | B |
| DEP-02 | Suppression programmée des enregistrements des clients trois mois après la clôture, avec préavis | Administrateur | B |
| DEP-03 | Dépôt audio volumineux, reprenable, par le navigateur | Gestionnaire, Administrateur | B |
| DEP-04 | Mise à disposition d'enregistrements au client par lien de téléchargement à durée limitée | Administrateur | B |

Une étude en confidentialité renforcée ne stocke aucun fichier sur la plateforme : le portail n'en garde que la fiche et le suivi des dépôts, les données restent sur un disque hors réseau.

### 3.3 Outil géographique d'identification des enjeux (obligatoire)

| Id | Fonction | Acteurs | Périmètre |
| --- | --- | --- | --- |
| GEO-01 | Importer le périmètre d'un projet (Shapefile multi-fichiers ou GeoPackage), contrôler et reprojeter sa projection | Administrateur | A |
| GEO-02 | Paramétrer la zone de recherche autour du périmètre | Administrateur | A |
| GEO-03 | Identifier les zonages concernés et les espèces à enjeu associées | Administrateur | A |
| GEO-04 | Visualiser le résultat sur carte et exporter en Excel | Administrateur | A |
| GEO-05 | Enregistrer l'analyse dans une étude et publier l'export dans son espace documentaire | Administrateur | A |
| GEO-06 | Lancer une recherche à partir d'une commune | Administrateur | B |
| GEO-07 | Ajouter les données Biodiv'AURA : présence et nombre d'occurrences par département | Administrateur | B |
| GEO-08 | Paramètres avancés : distance par type de zonage, filtres par groupe taxonomique et par statut | Administrateur | B |
| REF-01 | Mettre à jour les référentiels publics de façon versionnée | Administrateur | A en ligne de commande, B avec écran d'administration et historique |

Zonages couverts : ZNIEFF de type I et II, Natura 2000 (ZPS, ZSC, SIC), espaces protégés de l'INPN. Vérifié sur la base actuelle : les arrêtés de protection de biotope (1 051 zones), les réserves naturelles nationales (157) et régionales (183) exigés par la spécification sont bien présents dans la couche des espaces protégés.

Sur Biodiv'AURA, un point de cadrage. L'interface fournie (export n° 2 de l'instance GeoNature régionale, « Catalogue régional des taxons », Licence Ouverte 2.0, accès par jeton) donne pour chaque taxon le nombre d'occurrences et la date de dernière observation dans chacun des douze départements de la région. Elle ne contient aucune localisation plus fine. Elle permet donc de dire « espèce connue dans l'Ain, 340 occurrences, vue en 2025 », pas « espèce observée à moins de 5 km du projet ». Les exports de données précises existent sur la même instance mais concernent des parcs naturels régionaux et relèvent d'autres droits d'accès. GEO-07 est donc spécifié comme un contexte départemental affiché à côté des résultats par zonage. Aller plus loin suppose une convention avec l'observatoire.

### 3.4 Tableur de comptage des espèces (facultatif)

| Id | Fonction | Acteurs | Périmètre |
| --- | --- | --- | --- |
| TAB-01 | Générer le classeur Excel d'une région : feuille de référence des espèces et de leurs statuts, feuille de saisie qui complète les champs à partir du nom vernaculaire | Administrateur | B |
| TAB-02 | Régénérer le classeur après mise à jour des référentiels | Administrateur | B |
| TAB-03 | Surcharger une liste par un fichier fourni par l'administrateur (liste rouge plus récente que le référentiel national) | Administrateur | B |
| TAB-04 | Importer directement les listes rouges en PDF | Administrateur | P |

Le classeur généré se transmet aux clients, ce qui lève une ambiguïté de la spécification : elle réserve l'outil à l'administrateur mais décrit une saisie par le client.

Je déconseille TAB-04. La base BDC Statuts de l'INPN, déjà importée par l'application, regroupe les listes rouges mondiale, européenne, nationale et régionales ainsi que les statuts de protection, et l'application en lit déjà dix types (LRM, LRE, LRN, LRR, DH, DO, PN, PR, PD, DHFF). Elle devrait aussi porter les espèces déterminantes ZNIEFF, à vérifier sur la version 18. L'extraction de tableaux depuis des PDF hétérogènes est coûteuse et fragile, pour un gain limité aux listes parues entre deux versions du référentiel. TAB-03 couvre ce cas : le bureau fait déjà la veille et accepte de fournir les listes actualisées.

### 3.5 Messagerie (facultatif)

| Id | Fonction | Acteurs | Périmètre |
| --- | --- | --- | --- |
| MSG-01 | Échanger des messages dans un fil rattaché à une étude | Utilisateurs de l'étude | B |
| MSG-02 | Être notifié par e-mail d'un nouveau message ou d'un nouveau document | Utilisateurs de l'étude | B |

Pas de temps réel : les messages sont chargés à l'ouverture de l'étude et la notification passe par e-mail. C'est suffisant pour quelques échanges par semaine et évite une infrastructure de connexions persistantes.

### 3.6 Administration et exploitation

Tableau de bord de l'administrateur (demandes en attente, dépôts à traiter, suppressions à venir), consultation du journal d'audit, état des référentiels et de leurs versions, état de la synchronisation avec le stockage du bureau. Périmètre A pour les demandes en attente, B pour le reste.

### 3.7 Règles métier

Droits et documents :

1. Organisations et études sont cloisonnées. Un utilisateur ne voit que les études auxquelles il est rattaché ou invité. Une étude inaccessible répond « introuvable » et non « interdit », pour ne pas révéler son existence.
2. L'adhésion à une organisation existante est validée par un de ses gestionnaires ou par l'administrateur. La création d'une organisation est validée par l'administrateur, et son créateur en devient gestionnaire.
3. L'invité accède à l'étude en lecture seule sans rejoindre l'organisation qui l'invite. S'il n'a pas de compte, il s'inscrit d'abord. L'invitation est à usage unique et expire.
4. Le rôle de gestionnaire s'attribue sur une organisation, une étude ou un document, par l'administrateur ou par un gestionnaire de la même organisation. Il s'hérite vers le bas : gestionnaire d'une organisation vaut pour toutes ses études, gestionnaire d'une étude pour tous ses documents.
5. Un client ne supprime que les documents qu'il a ajoutés. L'administrateur modifie et supprime tous les documents.
6. Une suppression est logique, puis définitive après un délai de grâce.

Identification des enjeux :

7. Le périmètre est fourni en Shapefile (.shp, .shx, .dbf, .prj) ou en GeoPackage. Un fichier sans système de coordonnées identifiable est refusé avec un message explicite. Tout est reprojeté en Lambert 93 (EPSG:2154).
8. Sont retenus les zonages qui intersectent le périmètre ou se trouvent dans la zone de recherche, dont la distance est modifiable par l'administrateur.

Dépôts et conservation :

9. Les enregistrements fournis par un client sont supprimés trois mois après la clôture de l'étude. Ceux du bureau d'études sont conservés dix ans et relèvent de l'archivage, hors plateforme.
10. Au-delà de 300 Go, ou pour une étude en confidentialité renforcée, le dépôt se fait hors plateforme.

### 3.8 Perspectives

**Dépobio.** Génération des fichiers de dépôt légal d'inventaire à partir des données de suivi. Conséquence du choix du classeur Excel : les saisies restent dans des fichiers, il faudra donc importer le classeur rempli avant de produire le dépôt. À instruire sur le format attendu avant toute estimation.

**Agent IA.** Relecture des rapports d'étude et pré-remplissage des tableurs de déclaration. Non estimé. Point d'attention : il traiterait des documents confidentiels, ce qui contraint le choix du fournisseur.

**Partie publique.** Présentation du bureau et formulaire de contact, sur le même nom de domaine que le portail. Deux à trois jours.

## 4. Architecture

### 4.1 Vue d'ensemble

```mermaid
flowchart LR
  C[Navigateur client]
  A[Navigateur administrateur]

  subgraph VPS["Serveur loué UE, Docker Compose"]
    RP[Proxy inverse, TLS]
    API[API ASP.NET Core et SPA Vue]
    DB[(PostgreSQL et PostGIS)]
  end

  subgraph OS["Stockage objet UE"]
    DOCS[(Documents)]
    BUF[(Tampon audio)]
    BK[(Sauvegardes chiffrées)]
  end

  subgraph HOME["Bureau, réseau privé"]
    AG[Agent de synchronisation]
    ST[(Stockage du bureau)]
  end

  C --> RP
  A --> RP
  RP --> API
  API --> DB
  API --> DOCS
  C -. "envoi direct par liens signés" .-> BUF
  AG -- "connexions sortantes uniquement" --> API
  AG --> BUF
  AG --> DOCS
  AG --> ST
  DB -. "export quotidien chiffré" .-> BK
```

Trois zones, avec une source de vérité par type de donnée. Le serveur loué porte l'application et la base. Le stockage objet porte les documents partagés, le tampon audio et les sauvegardes. Le bureau garde ses dossiers de travail et l'audio, et n'accepte aucune connexion entrante.

### 4.2 Choix techniques

| Couche | Choix | Justification | Alternative écartée |
| --- | --- | --- | --- |
| Serveur | ASP.NET Core sur .NET 10 (LTS) | Le code existant est en C#. .NET 9 n'est plus maintenu depuis le 10 novembre 2026, .NET 10 l'est jusqu'en novembre 2028 | Rester en .NET 9 : plus de correctifs de sécurité |
| Organisation du code | Monolithe modulaire en couches | Une seule personne, un seul déploiement | Microservices : coût d'exploitation sans bénéfice à cette échelle |
| Accès aux données | EF Core avec Npgsql et NetTopologySuite, migrations versionnées | Déjà utilisé, la version Npgsql du projet existe dans l'historique Git | |
| Base | PostgreSQL 18 avec PostGIS 3.6 | Version majeure éprouvée. PostgreSQL 19 est sorti en novembre 2026, à adopter quand PostGIS et les images Docker auront suivi | SQLite : mono-écrivain, pas de serveur, géométrie gérée à la main |
| Client | Vue 3, Vuetify 3, Vite, Vue Router, Leaflet, état partagé avec Pinia | Déjà en place sauf Pinia | Rendu serveur MVC : réécriture de l'interface existante |
| Authentification | ASP.NET Core Identity, hachage Argon2id, cookie de session HttpOnly, Secure, SameSite | Révocation simple, pas de jeton lisible par un script | JWT en stockage local : exposé au vol par XSS |
| Stockage des documents | Interface de stockage avec deux implémentations : S3 compatible en production, système de fichiers en développement et en test | Change de fournisseur sans toucher au métier | Disque du serveur : cher au To, sauvegarde à construire |
| Dépôt volumineux | Envoi multipart par liens signés, directement du navigateur vers le tampon | Les octets ne traversent pas le serveur applicatif | Envoi au travers de l'API |
| Tâches de fond | Services hébergés .NET avec planification simple | Purges, préavis, synchronisations : quelques tâches quotidiennes | Ordonnanceur dédié : inutile à cette échelle |
| E-mails | Service transactionnel d'un fournisseur européen, avec SPF, DKIM et DMARC sur le domaine | Délivrabilité des invitations et des réinitialisations | Boîte Microsoft 365 du bureau : quotas et réputation mélangés au courrier courant |
| Déploiement | Docker Compose sur un serveur, proxy inverse avec certificats automatiques | Simple, reproductible, documentable | Kubernetes : disproportionné |
| Intégration continue | GitHub Actions, déjà en place et à nouveau au vert | | |
| Tickets | GitHub Issues et Projects | Déjà l'outil du dépôt, répond à l'exigence de ticketing du bloc 3 | Outil ITSM dédié : surdimensionné pour un client |

La spécification demande une « conception MVC ». Avec une API et une SPA, le patron reste présent et se documente ainsi : le modèle est le domaine et sa persistance côté serveur, les contrôleurs sont ceux de l'API, la vue est le client Vue qui consomme des DTO. Ce point a été validé : API et SPA conviennent.

### 4.3 Structure de la solution

| Projet | Rôle |
| --- | --- |
| `Chiro.Domain` | Entités, règles métier, politique d'autorisation. Aucune dépendance technique. |
| `Chiro.Application` | Cas d'usage : comptes, études, documents, analyses, dépôts. |
| `Chiro.Infrastructure` | EF Core et PostGIS, stockage, e-mail, import des référentiels, export Excel. |
| `Chiro.Api` | Contrôleurs, authentification, validation, sert aussi la SPA compilée. |
| `Chiro.Tools` | Ligne de commande : import et mise à jour des référentiels, création du premier administrateur. |
| `Chiro.Agent` | Agent de synchronisation installé au bureau (périmètre B). |
| `Chiro.Client` | SPA Vue. |
| `Chiro.Tests` | Tests unitaires et d'intégration, sur une vraie base PostGIS en conteneur. |

### 4.4 Modèle de données

Ébauche du MCD, à formaliser dans le lot de conception.

| Domaine | Entités |
| --- | --- |
| Identité | Utilisateur, Organisation, Adhésion (en attente, validée, refusée), Invitation (jeton haché, expiration, étude), AttributionRole (utilisateur, rôle, portée : organisation, étude ou document) |
| Études | Étude (organisation, statut, dates de clôture et d'archivage, confidentialité), AccèsÉtude (utilisateur, niveau, origine : rattachement ou invitation) |
| Documents | Document (étude, auteur, type, description, supprimé le), VersionDocument (clé de stockage, taille, empreinte SHA-256, type MIME, auteur, date), MotClé |
| Dépôts | Dépôt (classe, mode de transfert, état, origine client ou bureau, échéance de suppression), FichierDépôt (chemin, taille, empreinte) |
| Outils BE | AnalyseEnjeux (étude, géométrie du périmètre, paramètres, date, versions des référentiels utilisées) |
| Référentiels | ZoneÉcologique, Taxon, StatutTaxon, ZoneTaxon, Commune, PrésenceDépartementale, VersionRéférentiel |
| Échanges | Fil, Message |
| Traçabilité | JournalConnexion, ÉvénementAudit |

Le modèle des dépôts est posé dès le périmètre A, même si seul le suivi manuel arrive d'abord. L'arrivée de la chaîne audio change alors le mode de transfert, pas le schéma.

### 4.5 Modèle d'autorisation

C'est le point le plus sensible du projet : une erreur ici expose les documents d'un client à un autre.

L'administrateur est un attribut global du compte. Tous les autres droits sont des attributions à portée limitée. La permission effective sur une ressource est la plus forte de celles trouvées en remontant document, étude, organisation.

Trois règles de construction :

1. Une seule politique d'autorisation, dans `Chiro.Domain`, appelée par tous les cas d'usage. Aucun contrôle de droit écrit dans un contrôleur.
2. Toute requête de lecture part de l'ensemble des études accessibles à l'utilisateur. Il n'existe pas de chargement d'une étude ou d'un document par identifiant seul.
3. Une suite de tests d'isolation automatisés : pour chaque point d'entrée de l'API, un utilisateur d'une autre organisation doit recevoir « introuvable ». Elle fait partie de l'intégration continue et du cahier de tests.

### 4.6 Stockage documentaire

Les métadonnées sont en base, les fichiers dans le stockage objet sous une clé opaque, jamais sous le nom fourni par l'utilisateur. Chaque dépôt crée une version immuable avec son empreinte. Le téléchargement passe par l'API, qui contrôle le droit puis diffuse le fichier : c'est plus simple à auditer qu'un lien direct, et suffisant pour des documents de quelques Go au plus.

Contrôles à l'envoi : liste blanche d'extensions et de types, taille maximale par classe de dépôt, nom assaini. L'analyse antivirus est en périmètre B.

Le bureau garde une copie locale : l'agent de synchronisation rapatrie chaque nuit les documents de la plateforme, ce qui sert aussi de sauvegarde hors fournisseur.

### 4.7 Flux des dépôts audio

Décision prise : option 2 de `Audio_transfer_options.md`.

1. Le client ouvre un dépôt dans l'étude. Le navigateur établit le manifeste : liste des fichiers, tailles, empreintes.
2. Le portail délivre des liens signés à durée limitée. Le navigateur envoie les fichiers directement dans le tampon, en parallèle, par morceaux, avec reprise après interruption.
3. L'agent du bureau interroge le portail, télécharge les dépôts complets, vérifie les empreintes, puis confirme la réception.
4. Le portail supprime la copie du tampon. Une règle de cycle de vie du stockage supprime de toute façon ce qui a plus de N jours.
5. Le retour d'enregistrements vers un client suit le chemin inverse.

Le débit montant du client est le facteur limitant : 100 Go demandent environ 11 heures à 20 Mb/s et 2 heures à 100 Mb/s. D'où la limite de 300 Go et le maintien du disque physique.

### 4.8 Données de référence

| Source | Contenu | Usage | Mise à jour |
| --- | --- | --- | --- |
| INPN, ZNIEFF | Zonages de type I et II, listes d'espèces | Outil géographique | Par version, en ligne de commande |
| INPN, Natura 2000 | ZPS, ZSC, SIC, espèces | Outil géographique | Idem |
| INPN, espaces protégés | APB, réserves, autres protections | Outil géographique | Idem |
| TAXREF v18 | Taxons, noms vernaculaires | Tous les outils | Annuelle |
| BDC Statuts v18 | Listes rouges, protections, directives | Outil géographique, tableur | Annuelle |
| Découpage communal (IGN ou API Géo, à confirmer) | Contours des communes | Recherche à la commune | Annuelle |
| Biodiv'AURA, export GeoNature n° 2 | Occurrences par département | Contexte départemental | Synchronisation périodique par jeton |

Chaque import est enregistré comme une VersionRéférentiel, et chaque analyse garde les versions qu'elle a utilisées, pour qu'un résultat rendu à un client reste explicable après une mise à jour. L'import se fait dans des tables de préparation puis bascule en une transaction : une mise à jour interrompue ne laisse jamais un référentiel partiel, défaut déjà rencontré puis corrigé sur la version bureau.

Avec PostGIS, la recherche devient une requête `ST_DWithin` sur un index GiST. Les corrections en attente sur la version bureau sont absorbées par le portage : contrôle de la projection du périmètre, distance exportée comme nombre, libellés des sites Natura 2000.

### 4.9 Sécurité

| Sujet | Mesure |
| --- | --- |
| Mots de passe | Argon2id avec les paramètres recommandés par l'OWASP au moment de l'implémentation (au minimum 19 Mio de mémoire, 2 itérations, 1 fil), paramètres stockés avec l'empreinte et rehachage à la connexion quand ils évoluent. Longueur minimale de 12 caractères, refus des mots de passe compromis connus |
| Second facteur | TOTP obligatoire pour l'administrateur, codes de secours |
| Sessions | Cookie HttpOnly, Secure, SameSite. Jeton anti-CSRF sur les requêtes de modification. Expiration et invalidation au changement de mot de passe |
| Attaques par essais | Limitation de débit sur connexion, inscription et réinitialisation, verrouillage progressif |
| Énumération | Réponses identiques que le compte existe ou non |
| Jetons d'invitation et de réinitialisation | Aléatoires, à usage unique, expirants, stockés hachés |
| Cloisonnement | Section 4.5 |
| Fichiers | Section 4.6. Jamais servis depuis l'origine de l'application avec un type interprétable par le navigateur |
| Transport et navigateur | TLS partout, HSTS, politique de sécurité de contenu stricte, aucune ressource tierce |
| Secrets | Variables d'environnement du serveur, jamais dans le dépôt, qui est public |
| Base | Compte applicatif aux droits minimaux, base non exposée sur Internet |
| Traçabilité | Journal des connexions et des actions sensibles : droits, suppressions, téléchargements |
| Dépendances | Mises à jour automatisées et suivies dans l'intégration continue |
| Sauvegardes | Export quotidien chiffré de la base vers le stockage objet, copie rapatriée au bureau, test de restauration planifié |

Référentiel de vérification : OWASP ASVS niveau 1 en périmètre A, revue complète en B.

### 4.10 Données personnelles

Données traitées : identité et e-mail professionnel des utilisateurs et des invités, journaux de connexion, messages. Le bureau d'études est responsable de traitement. L'hébergeur, le stockage objet et le service d'e-mail sont des sous-traitants, choisis dans l'UE et liés par un accord de traitement.

À produire dans le lot de conception : registre des traitements, bases légales, durées de conservation (comptes inactifs, journaux, messages, invitations non utilisées), procédure d'exercice des droits, mentions légales et politique de confidentialité. Le seul cookie est celui de session, strictement nécessaire, donc sans bandeau de consentement. La durée de conservation des journaux est à fixer en suivant la recommandation de la CNIL, de l'ordre de six mois à un an, à vérifier lors de la rédaction.

### 4.11 Environnements et déploiement

| Environnement | Support | Usage |
| --- | --- | --- |
| Développement | Docker Compose local : PostGIS, stockage sur fichiers, e-mails capturés | Développement et tests |
| Recette | Même serveur que la production, pile Compose et base séparées, sous-domaine dédié | Recette par le bureau |
| Production | Serveur loué UE | Service réel |

Chaîne : chaque poussée déclenche compilation et tests. Une version étiquetée construit les images, les publie, puis les déploie en recette. Le passage en production est manuel. Les migrations de base sont appliquées au déploiement et une sauvegarde les précède.

À acquérir : un nom de domaine, un serveur, un espace de stockage objet, un compte d'e-mail transactionnel. Les coûts sont à chiffrer sur les grilles des fournisseurs au moment du choix. Seul ordre de grandeur vérifié à ce jour : le stockage objet, entre 7 et 16 € par To et par mois selon le fournisseur.

## 5. Piste infrastructure du bureau

Cette piste avance en parallèle du développement. Elle conditionne la chaîne audio mais pas les trois modules obligatoires.

**État.** 40 To sur une dizaine de disques de 4 To. 28 To d'archives dont 27,5 To d'audio (WAV, quelques WAC et W4V), 12 To pour les études en cours dont environ 1 To de données actives. Sauvegardes manuelles à l'état incertain. Conservation réglementaire de dix ans pour les enregistrements du bureau.

**Besoins exprimés.** Sauvegarde quotidienne du dossier Projets, hebdomadaire pour les sons. Quelques heures d'indisponibilité par an tolérées. Préférence pour l'investissement, avec des éléments à moins de 500 € pièce. Plusieurs milliers d'euros possibles avec anticipation. Changement de disque faisable par le bureau avec un tutoriel. Un informaticien dans le village.

**Scénario candidat**, issu de l'étude de stockage : NAS local de 4 à 6 baies avec redondance, onduleur, câblage filaire plutôt que répéteur, sauvegarde quotidienne chiffrée des données critiques dans le cloud, sauvegarde froide hebdomadaire de l'audio sur disques externes, soit une règle 3-2-1. Archivage en FLAC si le protocole de validation confirme que Sonochiro et Batsound donnent des résultats identiques, pour un gain attendu de 40 à 60 % sur l'audio.

**Décision à instruire.** Le NAS est le candidat principal, mais une option de stockage cloud doit être présentée avec des chiffres avant de trancher. Le comparatif attendu porte sur le coût total à cinq et dix ans pour 30 To, le temps de restauration, l'effort d'exploitation pour le bureau, la confidentialité, et le temps du premier envoi de 28 To par la ligne du domicile.

En attendant, l'agent de synchronisation peut tourner sur le poste Windows du bureau, avec la limite que les dépôts n'arrivent que lorsqu'il est allumé.

| Tâche | Charge estimée |
| --- | --- |
| Comparatif chiffré NAS et cloud, recommandation | 2 j |
| Exécution du protocole WAV vers FLAC | 2 j |
| Installation, migration des données, mise en place des sauvegardes | 3 j |
| Tutoriels : changement de disque, restauration, vérification des sauvegardes | 1 j |
| **Total** | **8 j** |

## 6. Plan de développement

### 6.1 Principes

Les trois modules obligatoires passent d'abord, dans l'ordre des dépendances : socle, comptes et droits, études et documents, outil géographique. Chaque lot se termine par une version déployable en recette, avec ses tests. Les tests automatisés sont comptés dans chaque lot, le lot de recette ne couvre que le cahier de tests et la recette par le bureau.

Définition de terminé pour un lot : code relu et fusionné, tests au vert en intégration continue, tests d'isolation étendus aux nouveaux points d'entrée, déploiement en recette, documentation technique à jour.

### 6.2 Périmètre A : les 40 jours de l'exercice

| Lot | Contenu | Bloc CDA | Charge |
| --- | --- | --- | --- |
| A0 Conception | Cahier des charges, cas d'utilisation UML, diagrammes de séquence des parcours sensibles, MCD et MLD, maquettes des écrans clés, registre des données personnelles | 1 | 5 j |
| A1 Socle | Passage à .NET 10, solution en couches, PostgreSQL et PostGIS, migrations, Docker Compose, intégration continue adaptée, squelette de la SPA (routage, session, client d'API), journalisation | 2 | 4 j |
| A2 Comptes et droits | CPT-01 à CPT-12 dans leur part A : inscription, validation, organisations, Argon2id, réinitialisation, TOTP, rôles à portée, invitations, écrans d'administration, tests d'isolation | 2 | 8 j |
| A3 Études et documents | ETU-01 à ETU-04, DOC-01 à DOC-05 dans leur part A : études, rattachements, dépôt, versions, métadonnées, règle de propriété, stockage, suppression logique | 2 | 7 j |
| A4 Outil géographique | GEO-01 à GEO-05 et REF-01 en ligne de commande : réimport des référentiels dans PostGIS, recherche spatiale, import et reprojection du périmètre, carte, export, enregistrement dans l'étude | 2 | 6 j |
| A5 Recette | Cahier de tests, procédure de recette, recette avec le bureau, corrections | 2 | 3 j |
| A6 Déploiement et sécurisation | Serveur, domaine, TLS, sauvegardes et test de restauration, durcissement, plans de déploiement, de maintenance avec tickets, et de sécurisation | 3 | 4 j |
| Marge | Aléas | | 3 j |
| **Total** | | | **40 j** |

Si le calendrier glisse, l'ordre de renoncement est le suivant, du premier sacrifié au dernier : filtrage par métadonnées (DOC-05), consultation des anciennes versions (l'enregistrement des versions reste), création d'organisation en libre-service (l'administrateur les crée), enregistrement de l'analyse dans l'étude (GEO-05). Le cloisonnement, Argon2id, le second facteur de l'administrateur et les sauvegardes ne sont pas négociables.

### 6.3 Périmètre B : la suite jusqu'à l'achèvement

| Lot | Contenu | Dépend de | Charge |
| --- | --- | --- | --- |
| B1 Dépôts et conservation | DEP-01, DEP-02 : classes de dépôt, suivi des dépôts physiques, suppression programmée avec préavis | A3 | 4 j |
| B2 Chaîne audio | DEP-03, DEP-04 : envoi reprenable vers le tampon, manifeste et empreintes, agent de synchronisation, retour au client | B1, choix du fournisseur de stockage | 8 j (6 à 10) |
| B3 Évolutions de l'outil géographique | GEO-06 recherche à la commune (2 j), GEO-07 Biodiv'AURA (3 j), GEO-08 paramètres avancés (2 j) | A4, jeton d'accès Biodiv'AURA | 7 j |
| B4 Tableur et référentiels | TAB-01 à TAB-03, écran d'administration des référentiels | A4 | 6 j |
| B5 Messagerie | MSG-01, MSG-02, notifications de nouveaux documents | A3 | 5 j |
| B6 Durcissement | Antivirus à l'envoi, supervision et alertes, recherche plein texte, écran d'audit, export RGPD, revue ASVS, accessibilité, guide utilisateur | A6 | 5 j |
| B7 Mise en service | Ouverture aux premiers clients, reprise des études en cours, retrait de l'application de bureau | B6 | 2 j |
| **Total développement** | | | **37 j** |
| Piste infrastructure (section 5) | | | 8 j |
| **Total périmètre B** | | | **45 j** |

Ordre recommandé : B1, puis B3 et B4 qui servent directement le travail quotidien du bureau, puis B6 et B7 pour ouvrir aux clients, enfin B2 et B5. La chaîne audio arrive tard parce qu'elle dépend de la piste infrastructure et que le disque physique reste une solution acceptable entre-temps. Si le bureau préfère recevoir l'audio en ligne plus tôt, B2 peut remonter juste après B1.

Achèvement complet : 85 jours environ, soit 40 pour le périmètre A et 45 pour le périmètre B, hors perspectives. Au tarif de l'exercice, le périmètre B représente 15 750 € HT.

### 6.4 Jalons et livrables CDA

| Jalon | Contenu | Livrables du titre |
| --- | --- | --- |
| J1, fin de A0 | Conception validée par le bureau | Bloc 1 : cahier des charges, spécifications (UML, MCD et MLD, conception MVC), données personnelles |
| J2, fin de A2 | Comptes et droits en recette | |
| J3, fin de A4 | Les trois modules obligatoires en recette | |
| J4, fin de A5 | Recette prononcée | Bloc 2 : prototype des trois modules, documentation technique, cahier de tests, procédure de recette |
| J5, fin de A6 | Production ouverte à l'administrateur | Bloc 3 : plans de déploiement, de maintenance avec tickets, de sécurisation |
| J6, fin de B7 | Production ouverte aux clients, application de bureau retirée | |
| J7, fin de B2 et B5 | Périmètre complet | |

Les dates seront posées quand le calendrier des trois blocs sera fourni. Deux points à trancher à ce moment : A1 peut démarrer avant J1 si la date du bloc 1 est proche, puisqu'il ne dépend pas de la conception détaillée ; et si le bloc 3 est évalué avant la fin du développement, A6 se déplace en déployant une version partielle.

### 6.5 Stratégie de test

| Niveau | Objet | Outil |
| --- | --- | --- |
| Unitaire | Politique d'autorisation, règles de propriété et de conservation, parseurs d'import | xUnit |
| Intégration | API de bout en bout sur une vraie base PostGIS en conteneur, tests d'isolation | xUnit, conteneurs de test |
| Client | Composants et logique d'état | Vitest |
| Parcours | Inscription, invitation, dépôt, téléchargement, analyse | Outil de test de navigateur, en B6 |
| Recette | Cahier de tests déroulé par le bureau sur l'environnement de recette | Manuel |

Les résultats spatiaux sont validés contre la base actuelle : mêmes zonages et mêmes effectifs d'espèces pour un jeu de périmètres de référence (2 011 477 associations entre zones et espèces attendues après import).

## 7. Risques

| Risque | Effet | Parade |
| --- | --- | --- |
| Défaut de cloisonnement | Fuite de documents entre clients, perte de confiance | Politique unique, tests d'isolation automatisés, revue dédiée avant ouverture aux clients |
| Sous-estimation de la charge | Périmètre A incomplet à l'échéance | Marge de 3 jours, ordre de renoncement défini, jalons intermédiaires |
| Développeur unique | Aucun relais en cas d'indisponibilité | Documentation, déploiement reproductible, tickets |
| Changement de format des sources publiques | Import en échec à une nouvelle version | Import en tables de préparation avec bascule, la version précédente reste en service |
| Inscription ouverte au public | Demandes abusives | Vérification de l'e-mail, validation par l'administrateur, limitation de débit |
| Débit montant insuffisant chez les clients | Chaîne audio peu utilisée | Disque physique conservé, mesure avant d'investir dans B2 |
| Décision de stockage non prise | B2 retardé | Agent sur le poste Windows en attendant |
| Accès Biodiv'AURA refusé ou limité | GEO-07 impossible | Fonction isolée, sans effet sur le reste |
| Perte de données en production | Documents de clients perdus | Sauvegarde quotidienne chiffrée, copie au bureau, test de restauration |
| Dépôt public | Fuite d'un secret | Secrets hors dépôt, détection dans l'intégration continue |

## 8. Suites immédiates

1. Fournir le calendrier des trois blocs pour dater les jalons.
2. Valider ou corriger les hypothèses de la section 9.
3. Démarrer A0 par les cas d'utilisation et le MCD, qui figent le modèle d'autorisation.
4. En parallèle, lancer le comparatif chiffré NAS et cloud de la piste infrastructure.

## 9. Hypothèses et points ouverts

Hypothèses retenues, à corriger si elles sont fausses :

1. Un membre d'une organisation ne voit pas toutes les études de celle-ci : il faut un rattachement explicite, sauf pour un gestionnaire de l'organisation. La spécification dit « études auxquelles il est rattaché ou invité » sans le préciser.
2. La suppression des enregistrements d'un client est automatique à l'échéance, après un préavis à l'administrateur qui peut la reporter.
3. Les documents légers sont stockés dans le stockage objet, comme le tampon audio.
4. Quelques dizaines d'organisations et d'études actives au plus. Le nombre d'études menées en parallèle n'a pas été précisé par le bureau.
5. Le tableur vise d'abord la région Auvergne-Rhône-Alpes.
6. L'application de bureau n'évolue plus, sauf correction bloquante, jusqu'à son retrait.

Points ouverts :

1. Calendrier des blocs et dates fixes.
2. Stockage du bureau : NAS ou cloud, après comparatif chiffré.
3. Fournisseurs : serveur, stockage objet, e-mail, nom de domaine.
4. Le bureau dispose-t-il d'un compte et d'un jeton pour l'interface d'export Biodiv'AURA ?
5. Présence des espèces déterminantes ZNIEFF dans BDC Statuts v18.
6. Source des contours communaux.
7. Débit montant réel de la ligne du bureau et débits habituels des clients.
8. Bibliothèque Argon2id et bibliothèque Excel capables de produire validations et formules, à choisir en A1 et B4.

## 10. Sources

Vérifiées les 27 et 30 décembre 2026.

- [Politique de support de .NET](https://dotnet.microsoft.com/support/policy)
- [Fin de support de .NET 8 et .NET 9](https://devblogs.microsoft.com/dotnet/dotnet-8-9-end-of-support/)
- [PostgreSQL](https://www.postgresql.org/)
- [Interface d'export Biodiv'AURA, export n° 2](https://donnees.biodiversite-auvergne-rhone-alpes.fr/api/exports/swagger/2)
- [Tarifs Backblaze B2](https://backblaze.com/cloud-storage/pricing)
- [Tarifs de stockage Scaleway](https://www.scaleway.com/en/pricing/storage/)
- Documents internes : `Spec_v2_source.md`, `Audio_transfer_options.md`, `Etude_Architecture_Stockage_Chiropterologie.docx`, `Protocole_Test_WAV_FLAC_Sonochiro_Batsound.docx`
