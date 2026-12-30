Application ChiroApp : accompagner les études d'impact 

Énoncé 

Le principal enjeu de ChiroApp est d'outiller un bureau d'études naturaliste dans la réalisation de ses études d'impact environnemental et dans le partage d'informations avec chacun de ses clients. 

Le sujet s'appuie sur un besoin réel exprimé par un bureau d'études. Ses clients sont des maîtres d'ouvrage publics et privés qui commandent des études environnementales pour des projets d'aménagement. Chaque étude nécessite l'échange de nombreux documents (rapports, cartes, inventaires) entre le bureau d’étude et le client tout au long de la mission. 

ChiroApp est une solution qui contient 2 volets : 

    une plateforme sécurisée qui centralise les études et leurs documents, maîtrise finement qui peut y accéder et y ajouter des documents, 

    des  outils qui permettront d’aider le bureau d'études à identifier des enjeux écologiques d'un projet. 

Besoins généraux identifiés 

Parmi les attentes fonctionnelles générales, nous retrouvons : 

    Un espace client sécurisé, cloisonné par organisation et par étude 

    Un espace documentaire propre à chaque étude 

    Une gestion fine des droits, par organisation, par étude et par document, avec partage d'une étude sur invitation 

    Des outils BE : identification des zones protégées et des espèces à enjeu d'un projet, tableur de comptage des espèces menacées 

    Un canal d'échange entre le client et le bureau d'études, et un espace d'administration 

Les acteurs 

    Visiteur anonyme : peut créer un compte, sous réserve de validation. 

    Utilisateur client : membre d'une organisation, il consulte les études auxquelles il est rattaché ou invité. Une organisation peut avoir plusieurs études et plusieurs utilisateurs aux droits différents. 

    Gestionnaire : rôle attribué à un utilisateur client sur une organisation, une étude ou un document. Il gère les documents, valide les adhésions à son organisation, attribue ou retire ce rôle à ses membres et invite des lecteurs sur ses études. 

    Administrateur (bureau d'études) : gère les organisations, les comptes, les études, les droits et l'ensemble des documents ; seul utilisateur des outils BE. 

Liste des modules et obligation de rendu 

Le projet étant mené en individuel, les spécifications fonctionnelles détaillées, le prototype et le cahier de tests couvrent les trois modules obligatoires. Les modules facultatifs figurent dans l'analyse générale (UML, MCD, priorisation). 

Module 
	

Obligatoire / Facultatif 

Comptes utilisateurs et droits 
	

Obligatoire 

Études et espace documentaire 
	

Obligatoire 

Outils BE : identification des enjeux (outil géographique) 
	

Obligatoire 

Outils BE : tableur de comptage des espèces 
	

Facultatif 

Échanges client (messagerie) 
	

Facultatif 

Liste des fonctionnalités attendues 

Modules 
	

Fonctions 
	

Acteurs 

Comptes utilisateurs et droits 
	

Créer un compte en rejoignant ou en créant une organisation 
	

Visiteur anonyme 

Valider ou refuser une demande d'adhésion à son organisation 
	

Gestionnaire / Administrateur 

Valider ou refuser la création d'une organisation 
	

Administrateur 

Créer et gérer les organisations et tous les comptes 
	

Administrateur 

Gérer son compte (profil, mot de passe) 
	

Utilisateur connecté 

Réinitialiser un mot de passe oublié 
	

Utilisateur non connecté 

Désactiver / supprimer un compte de son organisation 
	

Gestionnaire / Administrateur 

Attribuer ou retirer le rôle de gestionnaire à un membre 
	

Gestionnaire / Administrateur 

Inviter un lecteur sur ses études, avec ou sans compte 
	

Gestionnaire / Administrateur 

Études et espace documentaire 
	

Créer, modifier, archiver une étude et la rattacher à une organisation 
	

Administrateur 

Consulter ses études et leurs documents 
	

Utilisateur connecté 

Ajouter, renommer un document 
	

Gestionnaire / Administrateur 

Supprimer un document (règle de propriété ci-dessous) 
	

Gestionnaire / Administrateur 

Télécharger un document 
	

Utilisateur connecté 

Identification des enjeux 
	

Importer le périmètre géographique d'un projet 
	

Administrateur 

Paramétrer la zone de recherche autour du périmètre 
	

Administrateur 

Identifier les zonages concernés et les espèces à enjeu associées 
	

Administrateur 

Visualiser le résultat sur carte et exporter les résultats 
	

Administrateur 

Tableur de comptage 
	

Actualiser et exporter le tableur des espèces menacées d'une région 
	

Administrateur 

Messagerie 
	

Échanger des messages sur une étude 
	

Utilisateurs de l'étude 

Règles métier 

Droits et documents 

    Organisations et études ne sont pas visibles entre elles : un utilisateur ne voit que les études auxquelles il est rattaché ou invité. 

    Inscription : l'adhésion à une organisation existante est validée par un de ses gestionnaires ou par l'administrateur. La création d'une organisation est validée par l'administrateur et son créateur en devient gestionnaire. 

    Invitation : l'invité accède à l'étude en lecture seule, sans rejoindre l'organisation qui l'invite ; sans compte, il s'inscrit d'abord. 

    Le rôle de gestionnaire s'attribue sur une organisation, une étude ou un document, par l'administrateur ou un gestionnaire de la même organisation. 

    Un client ne supprime que les documents qu'il a ajoutés ; l'administrateur peut modifier et supprimer tous les documents. 

Identification des enjeux 

    Périmètre du projet au format SIG : Shapefile (.shp, .shx, .dbf et .prj pour la projection) ou GeoPackage (.gpkg). 

    L'outil croise ce périmètre avec les zonages de protection et d'inventaire (Natura 2000, ZNIEFF I et II, arrêtés de protection de biotope, réserves naturelles) issus des données publiques de l'INPN. 

    Sont retenus les zonages qui intersectent le périmètre ou se situent dans une zone de recherche autour de celui-ci, modifiable par l'administrateur. L'outil restitue ces zonages et les espèces à enjeu qui y sont recensées. 

Tableur de comptage 

    le tableur contient une base d’informations concernant les espèces d’une région (nom, statut de protection, etc.) qu’il faut régulièrement actualiser et qui permet de compléter automatiquement des champs lorsque le client entre le nom vernaculaire de l’espèce observée. 

Contraintes 

Réglementaires : RGPD, Données traitées : identité et e-mail professionnel des utilisateurs et des invités, journaux de connexion, messages. 

Confidentialité et données sensibles : Documents d'étude et localisation des projets confidentiels : aucun accès entre clients sans invitation d'un gestionnaire. 

Techniques : Import de fichiers SIG multi-fichiers (Shapefile) ou mono-fichier (GeoPackage) et gestion de leurs projections. Gestion du stockage des documents. 

Budget et délais : livraisons selon le calendrier des trois blocs de la formation. Budget de 14 000 € HT, soit 40 jours à 350 € HT par jour, tarif d'un développeur indépendant junior. 

Hors périmètre mais en perspectives d’évolution 

Ces éléments seront traités comme perspectives d'évolution, sans spécification détaillée ni développement : 

    Partie publique : présentation du bureau d'études, formulaire de contact. 

    Agent IA qui relit les rapports d'étude et complète les tableurs de déclaration obligatoires. 


Livrables 

Le sujet est suivi sur les trois blocs du titre CDA, avec les modalités des sujets de référence (dossier de 15 à 20 pages, soutenance de 20 minutes). 

Bloc 
	

Livrables 

Concevoir les solutions logicielles 
	

Cahier des charges, spécifications (UML, MCD/MLD, conception MVC), données personnelles 

Développer et tester 
	

Prototype des trois modules obligatoires, documentation technique, cahier de tests, procédure de recette 

Déployer et sécuriser 
	

Plans de déploiement, de maintenance (avec outil de ticketing) et de sécurisation 

 Notes 

Admin : Propriétaire du logiciel et administrateur. C’est le responsable du bureau d’étude 

Client : Les clients du bureau d’étude 

Utilisateur : utilisateurs de l’app (visiteurs, personnes authentifiées) 

Etat des lieux 

L'admin est la majeure partie du temps connecté à internet et il n’a pas un besoin permanent d’accéder à toutes ses données. Il dispose de Microsoft 365. Lorsqu’il utilise Q-gis ou checke les mails il est connecté à internet, la plupart du temps sur son réseau personnel, parfois en partage de connexion (sans limite). 

Il partage et récupère les documents de ses clients par mail. Il stocke tout sur disque dur externe HDD, et gère ses sauvegardes manuellement. Il utilise des fichiers office, des données cartographiques et des enregistrements audios. 

Il doit réglementairement conserver tous les enregistrements audios qu’il a réalisé 10 ans et les documents de l’étude. Une partie des données est faiblement confidentielle puisque publique, une partie des données de projet (tarifs, informations sur le projet) est commercialement confidentielle et pour des projets occasionnels, il y a une demande forte du client de confidentialité.  

Infrastructure et volumétries 

L’admin dispose pour son SI d’un site chez un hébergeur, d’un ordinateur portable sous windows 11 et de disques durs HDD de 4 To (environ 10 disques). 

Sur les 40 To, environ 28 sont uniquement dédiés à de l’archivage (principalement les enregistrements audios des études). 3 disques, soit 12 To servent aux études en cours (données à manipuler et accéder). 

Les clients fournissent régulièrement des enregistrements que l’admin analyse. Ces données ne sont conservées que durant l’étude et jusque 3 mois après la fin de l’étude. Leur volume est très variable suivant l’envergure du projet, la majeure partie de l’ordre de quelques centaines de Go (entre 50 et 200), jusqu’à 1 To. Aujourd’hui, le client envoie alors la donnée directement sur un disque dur à l’admin.  

Précisions sur le besoin 

Gestion documentaire 

Confirmation de l’admin sur le besoin : Il faut bien un portail pour que les clients puissent accéder à leur document et déposer des fichiers pour l’admin. On peut envisager plusieurs types de dépôts : 

    Les dépôts légers : documents office, PDF ou géographiques qui représentent au plus quelques Go, 

    Les dépôts d’enregistrements audio qui représentent régulièrement plusieurs dizaines voire centaines de Go, 

    Les dépôts exceptionnels de plus de 300 Go pour lesquels des règles de gestion différentes peuvent être définies. 

Sur les règles de gestion, il faut : 

    historiser les fichiers pour pouvoir suivre les évolutions. 

    Pouvoir ajouter des métadata aux fichiers (pour avoir une recherche efficace) 

    Pouvoir supprimer certains fichiers (les enregistrement son non réalisés par l’admin) après un délai suite à la clôture du projet 

Pour les cas ponctuels de besoin de confidentialité renforcée, une stratégie de stockage de la donnée sur un disque hors réseau. 

Il y a un vrai besoin d’évolution de l’infrastructure et toutes les solutions (infra locale ou sous-traitée) sont à étudier. 

Outil de cartographie 

Il serait pertinent d’ajouter la base les données de Biodiv'AURA Expert (https://atlas.biodiversite-auvergne-rhone-alpes.fr/).  

Dans les éléments de recherche, il faut creuser les paramètres de recherche. Il pourrait être pertinent de faire une recherche à la commune. 

Tableur d’inventaire 

Usage : L’utilisateur rentre le nom vernaculaire de l’espèce qu’il a observé et des données se complètent automatiquement.  

Le document comprend des sources qu’il faut maintenir à jour de façon automatique à partir de sources publiques. Un module complémentaire devrait permettre d’importer les listes rouges en pdf (voir liste ci-après). Actuellement, l’utilisateur fait une veille sur leur mise à jour, à voir l’opportunité de la mutualiser. Que l’utilisateur fournisse les listes actualisées est un mode de fonctionnement acceptable. 

Listes à utiliser pour mettre à jour les sources : 

    Listes rouges mondiales et européennes -> site 

    Listes Nationale, régionale -> souvent juste un lien pour télécharger le pdf 

    Espèce déterminante des ZNieff -> tableur (excel / open office) par région sur leur site. 

Dépobio 

Dépobio est un autre besoin de dépôt d’inventaire qui est mutualisable / automatisable, certaines données étant communes ou existantes dans des fichiers de suivi du client. 

Questions / réponses du client :

Pour l'option NAS il faut définir où il serait installé, les considérations à prendre en compte concernent la vitesse et fiabilité de l'internet, la sécurisation du lieu et la fiabilité de l'alimentation électrique :

    Où est-ce qu'il serait installé ? A la maison, dans mon bureau temporaire pour le moment et dans mon bureau définitif dans environ un an (j'espère finir les travaux en automne 2027).
    Quel abonnement internet (opérateur, offre pro / grand public, débits contractuels) ? Abonnement Grand Public chez Orange. Abonnement Livebox Fibre à 42€99 (je ne sais pas s'il y a des différences de débit avec la fibre. Box installée pour le moment dans la salle à manger mais j'envisage d'étudier la question d'installer un répétiteur dans mon futur bureau si besoin. Est-ce que ça serait utile ? Est-ce qu'il ne vaut pas mieux tirer un fil ?
    Bonus : sais-tu si tu as une IP fixe ? Aucune idée =)

Données existantes et volumes
D'après notre échange, tu as environ 28 To d'archives :

    Quelle est la part de l'audio sur ces 28 To (à la louche) ? 27,5 To de sons et 0,5To d'autres choses (rapports, tableurs, PDF, photos, etc)
    Sous quel format est enregistré l'audio ? Ce sont des formats WAV pour la très grande majorité et quelques format WAC (l'encêtre du WAV sur nos vieux boitiers) et W4V (du WAV compressé)
    Quelle est la durée moyenne d'un enregistrement audio ? La majorité en 5 et 15 secondes ; quelques enregistrements plus long mais pas plus d'une minute à ce jour
    Les données sont-elles sauvegardées en double (Si oui, quelle proportion ?) ? Normalement oui, à 100% A ce jour, j'ai plus trop d'idée d'où j'en suis des sauvegarde, d'où mon intérêt de travailler sur le sujet =)
    Les fichiers audio archivés sont-ils compressés ? Si non, est-ce qu'une compression sans perte serait acceptable réglementairement ? Je n'ai pas d'idée de la perte de qualité des sons en fonction des compressions. Peut-être faudrait-il qu'on fasse des tests.

Sur les 12 To disponibles qui concernent ton activité en cours :

    combien sont utilisés ? J'ai environ 1To de données que j'utilise très régulièrement car c'est ce qui concerne mes dossiers projet, commercial, compta, SIG, etc. Le reste, c'est des enregistrements, donc je les utilise pour l'analyse des sons au moment de la rédaction du rapport (globalement sur quelques semaines au plus long) et ensuite je supprime si ce ne sont pas mes enregistrements, sinon ça peut partir en archivage.
    a la grosse louche (ça peut être des fourchettes, sachant que l'objectif reste que tu sois toujours "opérationnel", donc il faut considérer le cas régulièrement le plus contraignant), combien tu as d'études actives en parallèle ? des louches, des fourchettes, il faut savoir ce que tu veux =). C'est compliqué de te répondre précisément, surtout que ça dépend de la temporalité que tu considères comme "en parallèle". Peut-être qu'on peut s'appeler pour cette question ?
    Idem fourchette pour le volume de données par étude ? Idem qu'au-dessus.
    Et pour une étude des ordres de grandeur de nombre de fichiers et taille par fichier ? Beaucoup (comprendre plus de 10 000) de petits fichiers ne se gèrent pas comme de gros fichiers. Vu que tu as des données SIG, ça peut être le cas aussi ? Ce qui va être le plus lourd, ce sont encore une fois les fichiers sons. Le reste, même le SIG, c'est généralement pas très lourd. Pour une étude simple, on va dire que ça va être entre 50 et 100Go de sons (ça fait déjà plusieurs milliers de fichiers à coup de fichier de 5 secondes). Les gros dossiers, je peux aller jusqu'à des dossiers de sons de plus de 500Go, voire rarement 1To. Sur ces gros dossiers, la taille des dossiers "projets" avec le SIG, les photos, les rapports, etc. ne change pas vraiment en poids.
    Quelle est ta tendance en termes d'activité (stable, croissance) ? Stable (je peux difficilement faire plus), même avec une volonté de faire un peu moins si j'y arrive un jour

Usage quotidien et postes de travail

Est-ce que tu pourrais me décrire ta procédure d'analyse des enregistrements ? Ce qui m'importe particulièrement c'est de comprendre les flux de données (tu peux même me faire un schéma papier si c'est plus rapide pour toi ;), avec les durées de transfert pour les phases qui durent). Ce que j'imagine, peut-être à tort, c'est un process du genre : Enregistrement sur une carte microSD -> transfert sur un disque dur -> copie du disque sur le PC -> traitement -> Enregistrement des données traitées (tableur ?) -> suppression de la copie de travail

J'essaye en mail et je te ferai un petit schéma si c'est trop le bordel :
Enregistrement des sons sur une carte SD
Déchargement de la carte SD sur le disque dur SSD quand je reviens au bureau (avec option déchargement intermédiaire sur un DDE si je suis en déplacement et que j'ai besoin de vider la carte SD parce que je repose mon boitier sans repasser par le bureau
Décompression (si WAC ou W4V) et découpage si nécessaire des sons via Kaleidoscope pour avoir des fichiers de 5s maximum (doublement temporaire du poids car deux dossiers avec des sons ; le découpage ne sera peut-être plus d'actualité dans les années à venir)
Analyse automatique par le logiciel Sonochiro, logiciel sur mon ordinateur fixe
Transfert des sons sur les DDE de sons (HDD)
Vérification manuelle des sons en allant les chercher sur les DDE pour les afficher dans le logiciel Batsound
Suppression quelques temps après le rendu de l'étude si ce ne sont pas mes sons et sinon sauvegarde sur un deuxième DDE HDD (rythme de sauvegarde très aléatoire actuellement)

Clients et dépôts
Est-ce qu'il y a un risque de concurrence (plusieurs clients qui cherchent à te transférer de gros volumes de données) ? J'en doute mais autant vérifier. Il y a des périodes de l'année où j'ai plusieurs clients qui m'envoie des sons à analyser sur plusieurs projets oui. Après, dans l'idée, je tri généralement assez rapidement ensuite pour faire au moins tourner sur Sonochiro rapidement afin d'avoir une idée du temps que je vais devoir prévoir pour l'analyse des sons en fonction des résultats.
Les clients ont-ils besoin de télécharger des gros volumes en retour (les enregistrements que tu as fait pour leur compte) ? Ca arrive aussi mais beaucoup moins régulièrement.

Administration et exploitation

Plutôt pour les options cloud sous-traité :

    Quelle fréquence de sauvegarde (journalière, hebdomadaire )? Je pensais à du journalier pour mon dossier "Projets", Hebdomadaire pour les sons sera largement suffisant je pense.
    Quelle durée d'indisponibilité max (pas d'inquiétude, les ordres de grandeur habituels c'est quelques heures par an). Pour les fichiers sons, quelques heures par an ça n'est clairement pas un souci. Pour le dossier "Projets" ça peut être un peu plus chiant en fonction de quand ça tombe. Mais si ça n'est que quelques heures par an, ça reste tolérable.

Pour le NAS :

    Avec la procédure qui va bien, est-ce que tu te sens / veux te charger des opérations de changement de disque lorsqu'ils seront pleins ? Ca devrait être dans mes cordes si tu me fais un joli tuto =)
    Est-ce que tu as déjà une ressource pro à proximité pour aider en cas de panne et/où pour l'installation ? Oui, il y a un informaticien / électronicien à son compte dans le village. Sinon, à Nantua, j'ai cru voir qu'il y avait quelqu'un aussi. Pour des pannes plus grosses, je peux aussi passer par LDLC de Bourg-en-Bresse chez qui j'ai pris mes ordinateurs et chez qui je vais faire les checks réguliers.

Budget

    Si investissement, amortissement a partir de quel montant et sur quelle durée ? Chez Natura, si un élément coûte plus de 500€, ça part en investissement comptable. Donc je dois t'avouer que si ce sont des commandes de choses qui font moins de 500€ à l'unité, ça peut m'arranger. Je peux m'arranger pour la durée d'un amortissement. Difficile de te dire quelque chose de précis sur cette question car je n'ai aucune idée de combien peut coûter une installation de ce type. Mais mon acitivité me permet de prévoir un budget de plusieurs milliers d'euros si besoin et si je prévois un peu en avance pour avoir la trésorerie.
    Préférence entre investissement ou charge régulière ? Préférence pour un investissement pour le moment.

