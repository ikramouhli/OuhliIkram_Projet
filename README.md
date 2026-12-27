# Gestion d'École — OuhliIkram_MVC

Application web ASP.NET Core MVC de gestion scolaire : filières, classes, matières, étudiants,
enseignants, affectations, notes et absences, avec authentification par rôles.

Projet de fin de module .NET — Étudiante : **Ikram Ouhli**.

---

## 1. Description

**Gestion d'École** centralise dans une seule application web les informations d'un établissement scolaire.
Chaque utilisateur se connecte avec un compte et accède à un espace adapté à son rôle :
Administrateur, Enseignant ou Étudiant.

- Interface entièrement en **français**, thème vert (sauge / menthe).
- Vues **Razor + Bootstrap**, **aucun framework JavaScript** (React, Angular, Vue…).
- Recherche et pagination sur toutes les listes d'administration.
- Tableau de bord Administrateur avec cartes de statistiques.
- Données de démonstration chargées automatiquement (sans doublon au redémarrage).

## 2. Besoin traité

Une école doit gérer beaucoup d'informations dispersées (listes d'étudiants, emplois du temps,
notes, absences). L'application répond au besoin de **centraliser** ces données et de les rendre
accessibles selon le profil :

- L'**Administrateur** gère les référentiels (filières, classes, matières), les personnes
  (étudiants, enseignants), les affectations (quel enseignant enseigne quelle matière dans
  quelle classe) et la création des comptes.
- L'**Enseignant** saisit et modifie les notes et les absences **uniquement** de ses classes et matières.
- L'**Étudiant** consulte **uniquement** ses propres notes, ses absences et son bulletin (moyennes
  par matière et moyenne générale pondérée par les coefficients).

## 3. Technologies

| Élément | Choix |
|---|---|
| Langage | C# |
| Framework | ASP.NET Core MVC (cible `net11.0`, ≥ .NET 8 requis) |
| ORM | Entity Framework Core 11.0.1 (migrations) |
| Base de données | SQL Server Express (`DB_OuhliIkram`) |
| Authentification | ASP.NET Core Identity (utilisateurs + rôles) |
| Front-end | Vues Razor + Bootstrap (CSS), thème vert sauge/menthe |
| Secrets | `dotnet user-secrets` (aucun mot de passe dans le code ou Git) |

## 4. Schéma des tables

8 tables métier reliées par des clés étrangères (relations 1-N et N-N). Toutes les clés étrangères
utilisent `DeleteBehavior.Restrict`.

| Table | Clé primaire | Clés étrangères | Relations |
|---|---|---|---|
| **Filiere** | Id | — | 1-N vers **Classe** |
| **Classe** | Id | FiliereId → Filiere | 1-N vers **Etudiant** ; 1-N vers **Affectation** |
| **Etudiant** | Id | ClasseId → Classe | 1-N vers **Note** et **Absence** |
| **Enseignant** | Id | — | 1-N vers **Affectation** |
| **Matiere** | Id | — | 1-N vers **Affectation**, **Note** et **Absence** |
| **Affectation** | Id | ClasseId → Classe, MatiereId → Matiere, EnseignantId → Enseignant | Relie Classe, Matiere et Enseignant (N-N Classe ↔ Matiere) |
| **Note** | Id | EtudiantId → Etudiant, MatiereId → Matiere | Relie Etudiant et Matiere (N-N) |
| **Absence** | Id | EtudiantId → Etudiant, MatiereId → Matiere | Liée à Etudiant et Matiere |

**Contraintes d'intégrité en base**

- Index unique sur `Filiere.Code`, `Matiere.Code` et `Etudiant.Matricule`.
- Index unique sur le couple `(ClasseId, MatiereId)` de la table `Affectation`
  (un seul enseignant par matière et par classe).
- `CHECK` sur `Matiere.Coefficient` : `[Coefficient] > 0`.
- `CHECK` sur `Note.Valeur` : `[Valeur] >= 0 AND [Valeur] <= 20`.
  (Les mêmes bornes sont validées dans les ViewModels via des annotations.)

Représentation simplifiée :

```
Filiere 1 ──── N Classe 1 ──── N Etudiant
                   │                 │
                   │ (N-N via Affectation)     │ 1-N
                   │                 ├─── N Note  ────┐
                   └─── N Affectation │               │ (Note relie Etudiant et Matiere)
                          │          └─── N Absence ──┤
                          N                            │ N
                     Enseignant              Matiere ──┘
```

## 5. Rôles

| Rôle | Droits |
|---|---|
| **Admin** | Gère filières, classes, matières, étudiants, enseignants, affectations et comptes ; accède au tableau de bord. |
| **Enseignant** | Saisit et modifie les notes et absences de ses classes et matières uniquement (contrôle serveur de l'appartenance). |
| **Etudiant** | Consulte uniquement ses propres notes, absences et son bulletin. |

> Aucune inscription publique : seul l'Admin crée les comptes Enseignant et Etudiant.

## 6. Installation

### Prérequis

- SDK .NET (version 11 ou supérieure).
- SQL Server Express installé (instance par défaut `.\SQLEXPRESS`).
- Outil CLI Entity Framework : `dotnet tool install --global dotnet-ef` (version 11.0.1).

### 1) Cloner le dépôt

```powershell
git clone https://github.com/ikramouhli/OuhliIkram_Projet.git
cd OuhliIkram_Projet
```

### 2) Configurer les secrets (aucun vrai mot de passe dans le code)

Les mots de passe ne sont **jamais** écrits dans le code ni dans Git : ils sont lus dans
`dotnet user-secrets`. Depuis le dossier du projet `OuhliIkram_MVC` :

```powershell
dotnet user-secrets set "Seed:Admin:Email" "admin@exemple.local"
dotnet user-secrets set "Seed:Admin:Password" "<MotDePasseAdmin>"
# Optionnel : active la création des comptes de démonstration (Enseignant / Etudiant)
dotnet user-secrets set "Seed:Demo:Password" "<MotDePasseDemo>"
```

- Le compte Admin est créé au démarrage si `Seed:Admin:Email` et `Seed:Admin:Password` sont définis.
- Les comptes de démonstration (enseignants / étudiants) sont créés seulement si `Seed:Demo:Password`
  est défini ; les comptes existants ne sont jamais dupliqués.
- Le mot de passe doit respecter la politique Identity : 8 caractères minimum, avec majuscule,
  minuscule, chiffre et caractère spécial.

### 3) Base de données et migrations

La chaîne de connexion est définie dans `OuhliIkram_MVC/appsettings.json` :

```
Server=.\SQLEXPRESS;Database=DB_OuhliIkram;Trusted_Connection=True;TrustServerCertificate=True
```

Créer/mettre à jour la base `DB_OuhliIkram` en appliquant les migrations :

```powershell
cd OuhliIkram_MVC
dotnet ef database update
```

### 4) Lancer l'application

```powershell
dotnet run
```

Puis ouvrir l'URL affichée (par défaut `http://localhost:5130`). Se connecter avec le compte Admin
créé à l'étape 2.

### Données de démonstration

Au démarrage, l'application crée (une seule fois, sans doublon) :

- 2 filières, 3 classes, 4 matières ;
- 2 enseignants et 4 étudiants ;
- quelques affectations, notes et absences.

Les emails de démonstration suivent le modèle `prenom.nom@ecole.demo`, et le mot de passe des
comptes de démonstration est celui de `Seed:Demo:Password`.

## 7. Captures d'écran

Les captures sont attendues dans le dossier [`docs/captures/`](docs/captures/).
Voir [`docs/captures/LISEZMOI.txt`](docs/captures/LISEZMOI.txt) pour la liste des fichiers.

> Remplacer les liens ci-dessous une fois les images ajoutées :
>
> ![Page d'accueil](docs/captures/accueil.png)
> ![Tableau de bord Admin](docs/captures/dashboard-admin.png)
> ![Connexion](docs/captures/connexion.png)

## 8. Structure du projet

```
OuhliIkram_Solution/
├── CONSIGNES.md
├── README.md
├── docs/captures/            # captures d'écran
└── OuhliIkram_MVC/
    ├── Controllers/          # logique des requêtes
    ├── Models/               # modèles hors base (OperationResult, PagedResult, ErrorViewModel…)
    ├── Entity/               # entités du domaine (tables)
    ├── Data/                 # ApplicationDbContext, DbSeeder
    ├── ViewModels/           # modèles des vues et des formulaires
    ├── Services/             # logique applicative (interfaces + implémentations)
    ├── Views/                # pages Razor
    ├── Migrations/           # historique de la base
    └── wwwroot/              # CSS, JS, images (site.css = thème vert)
```
