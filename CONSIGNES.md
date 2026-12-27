# Projet de fin de module .NET : Gestion d'École

Étudiante : Ikram Ouhli. Projet individuel.
But : une application web qui répond à un besoin réel (approche startup) : centraliser les classes, les étudiants, les enseignants, les notes et les absences d'une école.

## Règles obligatoires

- ASP.NET Core MVC, C#, .NET 10 (la consigne demande .NET 8 ou plus).
- Entity Framework Core avec migrations, SQL Server.
- Aucun framework JavaScript (React, Angular, Vue.js ou autre). Vues Razor et Bootstrap.
- Au minimum 7 tables métier avec clé primaire, reliées par des clés étrangères, avec des relations 1-N et N-N.
- Login, logout, gestion des rôles, autorisation d'accès, validation des formulaires.

## Noms à respecter strictement

- Solution : `OuhliIkram_Solution`
- Projet : `OuhliIkram_MVC`
- Base de données : `DB_OuhliIkram`
- Dépôt Git : `OuhliIkram_Projet` (public)

## Dossiers du projet MVC (9)

| Dossier | Contenu |
|---|---|
| Controllers | Logique des requêtes |
| Models | Modèles hors base de données (erreurs, objets d'échange) |
| Entity | Entités du domaine (les classes mappées en tables) |
| Data | DbContext, configuration des relations, données initiales |
| ViewModels | Modèles des vues et des formulaires |
| Services | Logique applicative (interfaces et implémentations) |
| Views | Pages Razor |
| Migrations | Historique de la base |
| wwwroot | CSS, JS, images |

## Base de données

| Table | Relations |
|---|---|
| Filiere | 1-N vers Classe |
| Classe | 1-N vers Etudiant |
| Etudiant | 1-N vers Note et Absence |
| Enseignant | 1-N vers Affectation |
| Matiere | 1-N vers Affectation, Note et Absence |
| Affectation | Relie Classe, Matiere et Enseignant (N-N Classe et Matiere) |
| Note | Relie Etudiant et Matiere (N-N) |
| Absence | Liée à Etudiant et Matiere |

Utiliser `DeleteBehavior.Restrict` sur les clés étrangères pour éviter les cascades multiples refusées par SQL Server.

## Rôles (ASP.NET Core Identity)

- **Admin** : gère les filières, classes, matières, étudiants, enseignants, affectations et comptes.
- **Enseignant** : saisit et modifie les notes et les absences de ses classes et matières uniquement.
- **Etudiant** : consulte uniquement ses propres notes et absences.

Login et logout dans un `AccountController` avec des vues MVC. Pas d'inscription publique : l'Admin crée les comptes.

## Sécurité

- Le dépôt est public : aucun mot de passe ni clé d'API dans le code ou dans Git. Utiliser `dotnet user-secrets`.
- `[Authorize]` sur les contrôleurs, avec vérification que l'utilisateur n'accède qu'à ses propres données.
- Jeton anti-falsification sur tous les formulaires POST.
- Validation côté serveur (`ModelState`) avec des annotations sur les ViewModels.

## Phases (une à la fois)

1. Entités, DbContext, relations, première migration, création de `DB_OuhliIkram`.
2. Identity, rôles, compte Admin initial (mot de passe lu dans user-secrets), login et logout.
3. CRUD Admin : Filiere, Classe, Matiere.
4. CRUD Admin : Etudiant, Enseignant, Affectation.
5. Espace Enseignant : notes et absences.
6. Espace Etudiant : consultation des notes, moyenne et absences.
7. Tableau de bord, recherche, pagination, mise en page, données de démonstration.
8. README (installation, captures d'écran) et vérification finale des consignes.
9. Bonus, après tout le reste : chatbot IA avec Azure OpenAI et historique des conversations (tables Conversation et Message, clé dans user-secrets).

## Méthode de travail pour l'assistant de code

- Faire une seule phase à la fois, puis s'arrêter et attendre ma validation.
- Après chaque phase : lancer `dotnet build`, corriger les erreurs, expliquer les fichiers créés et comment tester.
- Proposer le message de commit à la fin de chaque phase.
