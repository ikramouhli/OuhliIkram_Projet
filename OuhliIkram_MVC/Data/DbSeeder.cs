using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OuhliIkram_MVC.Entity;

namespace OuhliIkram_MVC.Data;

/// <summary>
/// Données initiales : création des rôles, du compte Administrateur et
/// d'un jeu de données de démonstration.
/// Aucun mot de passe n'est codé en dur : ils sont lus dans la configuration
/// (user-secrets en développement). Le seeding est idempotent : il ne crée
/// pas de doublons lorsqu'il est relancé au démarrage.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        var context = services.GetRequiredService<ApplicationDbContext>();

        // 1) Les trois rôles de l'application.
        string[] roles = { "Admin", "Enseignant", "Etudiant" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        // 2) Compte Administrateur, uniquement si la configuration fournit email + mot de passe.
        var adminEmail = configuration["Seed:Admin:Email"];
        var adminPassword = configuration["Seed:Admin:Password"];

        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser is null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded && !await userManager.IsInRoleAsync(adminUser, "Admin"))
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
            else if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        // 3) Jeu de données de démonstration (idempotent).
        await SeedDemoDataAsync(context, userManager, configuration);
    }

    private static async Task SeedDemoDataAsync(
        ApplicationDbContext context,
        UserManager<IdentityUser> userManager,
        IConfiguration configuration)
    {
        // ----- Filières -----
        var filiereDD = await context.Filieres.FirstOrDefaultAsync(f => f.Code == "DD");
        if (filiereDD is null)
        {
            filiereDD = new Filiere { Code = "DD", Nom = "Développement Digital", Description = "Filière dédiée au développement de logiciels et d'applications web." };
            context.Filieres.Add(filiereDD);
        }

        var filiereGE = await context.Filieres.FirstOrDefaultAsync(f => f.Code == "GE");
        if (filiereGE is null)
        {
            filiereGE = new Filiere { Code = "GE", Nom = "Gestion des Entreprises", Description = "Filière orientée gestion, comptabilité et organisation des entreprises." };
            context.Filieres.Add(filiereGE);
        }

        await context.SaveChangesAsync();

        // ----- Classes -----
        var classeDD1 = await context.Classes.FirstOrDefaultAsync(c => c.Nom == "DD1");
        if (classeDD1 is null)
        {
            classeDD1 = new Classe { Nom = "DD1", Niveau = "1ère année", FiliereId = filiereDD.Id };
            context.Classes.Add(classeDD1);
        }

        var classeDD2 = await context.Classes.FirstOrDefaultAsync(c => c.Nom == "DD2");
        if (classeDD2 is null)
        {
            classeDD2 = new Classe { Nom = "DD2", Niveau = "2ème année", FiliereId = filiereDD.Id };
            context.Classes.Add(classeDD2);
        }

        var classeGE1 = await context.Classes.FirstOrDefaultAsync(c => c.Nom == "GE1");
        if (classeGE1 is null)
        {
            classeGE1 = new Classe { Nom = "GE1", Niveau = "1ère année", FiliereId = filiereGE.Id };
            context.Classes.Add(classeGE1);
        }

        await context.SaveChangesAsync();

        // ----- Matières -----
        var matiereMath = await context.Matieres.FirstOrDefaultAsync(m => m.Code == "MATH");
        if (matiereMath is null)
        {
            matiereMath = new Matiere { Code = "MATH", Nom = "Mathématiques", Coefficient = 3 };
            context.Matieres.Add(matiereMath);
        }

        var matiereProg = await context.Matieres.FirstOrDefaultAsync(m => m.Code == "PROG");
        if (matiereProg is null)
        {
            matiereProg = new Matiere { Code = "PROG", Nom = "Programmation C#", Coefficient = 4 };
            context.Matieres.Add(matiereProg);
        }

        var matiereWeb = await context.Matieres.FirstOrDefaultAsync(m => m.Code == "WEB");
        if (matiereWeb is null)
        {
            matiereWeb = new Matiere { Code = "WEB", Nom = "Développement Web", Coefficient = 3 };
            context.Matieres.Add(matiereWeb);
        }

        var matiereGest = await context.Matieres.FirstOrDefaultAsync(m => m.Code == "GEST");
        if (matiereGest is null)
        {
            matiereGest = new Matiere { Code = "GEST", Nom = "Gestion financière", Coefficient = 2 };
            context.Matieres.Add(matiereGest);
        }

        await context.SaveChangesAsync();

        // ----- Enseignants -----
        var demoPassword = configuration["Seed:Demo:Password"];

        var enseignantAlami = await context.Enseignants.FirstOrDefaultAsync(e => e.Email == "karim.alami@ecole.demo");
        if (enseignantAlami is null)
        {
            enseignantAlami = new Enseignant { Nom = "Alami", Prenom = "Karim", Email = "karim.alami@ecole.demo", Specialite = "Développement logiciel" };
            context.Enseignants.Add(enseignantAlami);
        }

        var enseignantBennani = await context.Enseignants.FirstOrDefaultAsync(e => e.Email == "salma.bennani@ecole.demo");
        if (enseignantBennani is null)
        {
            enseignantBennani = new Enseignant { Nom = "Bennani", Prenom = "Salma", Email = "salma.bennani@ecole.demo", Specialite = "Mathématiques appliquées" };
            context.Enseignants.Add(enseignantBennani);
        }

        await context.SaveChangesAsync();

        // ----- Étudiants -----
        var etudiantElIdrissi = await context.Etudiants.FirstOrDefaultAsync(e => e.Matricule == "ETU001");
        if (etudiantElIdrissi is null)
        {
            etudiantElIdrissi = new Etudiant { Matricule = "ETU001", Nom = "El Idrissi", Prenom = "Youssef", Email = "youssef.elidrissi@ecole.demo", DateNaissance = new DateTime(2005, 3, 14), ClasseId = classeDD1.Id };
            context.Etudiants.Add(etudiantElIdrissi);
        }

        var etudiantTazi = await context.Etudiants.FirstOrDefaultAsync(e => e.Matricule == "ETU002");
        if (etudiantTazi is null)
        {
            etudiantTazi = new Etudiant { Matricule = "ETU002", Nom = "Tazi", Prenom = "Lina", Email = "lina.tazi@ecole.demo", DateNaissance = new DateTime(2006, 7, 22), ClasseId = classeDD1.Id };
            context.Etudiants.Add(etudiantTazi);
        }

        var etudiantChraibi = await context.Etudiants.FirstOrDefaultAsync(e => e.Matricule == "ETU003");
        if (etudiantChraibi is null)
        {
            etudiantChraibi = new Etudiant { Matricule = "ETU003", Nom = "Chraibi", Prenom = "Omar", Email = "omar.chraibi@ecole.demo", DateNaissance = new DateTime(2004, 11, 2), ClasseId = classeDD2.Id };
            context.Etudiants.Add(etudiantChraibi);
        }

        var etudiantSefrioui = await context.Etudiants.FirstOrDefaultAsync(e => e.Matricule == "ETU004");
        if (etudiantSefrioui is null)
        {
            etudiantSefrioui = new Etudiant { Matricule = "ETU004", Nom = "Sefrioui", Prenom = "Nada", Email = "nada.sefrioui@ecole.demo", DateNaissance = new DateTime(2005, 9, 30), ClasseId = classeGE1.Id };
            context.Etudiants.Add(etudiantSefrioui);
        }

        await context.SaveChangesAsync();

        // ----- Comptes Identity de démonstration -----
        // Créés uniquement si un mot de passe de démonstration est fourni par la configuration.
        if (!string.IsNullOrWhiteSpace(demoPassword))
        {
            enseignantAlami.IdentityUserId = await EnsureUserAsync(userManager, enseignantAlami.Email, demoPassword, "Enseignant");
            enseignantBennani.IdentityUserId = await EnsureUserAsync(userManager, enseignantBennani.Email, demoPassword, "Enseignant");
            etudiantElIdrissi.IdentityUserId = await EnsureUserAsync(userManager, etudiantElIdrissi.Email, demoPassword, "Etudiant");
            etudiantTazi.IdentityUserId = await EnsureUserAsync(userManager, etudiantTazi.Email, demoPassword, "Etudiant");
            etudiantChraibi.IdentityUserId = await EnsureUserAsync(userManager, etudiantChraibi.Email, demoPassword, "Etudiant");
            etudiantSefrioui.IdentityUserId = await EnsureUserAsync(userManager, etudiantSefrioui.Email, demoPassword, "Etudiant");
            await context.SaveChangesAsync();
        }

        // ----- Affectations -----
        await EnsureAffectationAsync(context, classeDD1.Id, matiereProg.Id, enseignantAlami.Id);
        await EnsureAffectationAsync(context, classeDD1.Id, matiereMath.Id, enseignantBennani.Id);
        await EnsureAffectationAsync(context, classeDD2.Id, matiereWeb.Id, enseignantAlami.Id);
        await EnsureAffectationAsync(context, classeGE1.Id, matiereGest.Id, enseignantBennani.Id);
        await context.SaveChangesAsync();

        // ----- Notes -----
        await EnsureNoteAsync(context, etudiantElIdrissi.Id, matiereProg.Id, TypeEvaluation.Controle, 15.5m, -20);
        await EnsureNoteAsync(context, etudiantElIdrissi.Id, matiereProg.Id, TypeEvaluation.Examen, 14m, -5);
        await EnsureNoteAsync(context, etudiantElIdrissi.Id, matiereMath.Id, TypeEvaluation.Controle, 12m, -18);
        await EnsureNoteAsync(context, etudiantTazi.Id, matiereProg.Id, TypeEvaluation.Controle, 13m, -20);
        await EnsureNoteAsync(context, etudiantTazi.Id, matiereMath.Id, TypeEvaluation.Controle, 16m, -18);
        await EnsureNoteAsync(context, etudiantChraibi.Id, matiereWeb.Id, TypeEvaluation.Controle, 17m, -15);
        await EnsureNoteAsync(context, etudiantSefrioui.Id, matiereGest.Id, TypeEvaluation.Controle, 11m, -16);
        await context.SaveChangesAsync();

        // ----- Absences -----
        await EnsureAbsenceAsync(context, etudiantElIdrissi.Id, matiereProg.Id, -6, false, "Absence non justifiée");
        await EnsureAbsenceAsync(context, etudiantTazi.Id, matiereMath.Id, -8, true, "Certificat médical");
        await context.SaveChangesAsync();
    }

    private static async Task<string?> EnsureUserAsync(UserManager<IdentityUser> userManager, string email, string password, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await userManager.CreateAsync(user, password);
            if (!result.Succeeded)
            {
                return null;
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }

        return user.Id;
    }

    private static async Task EnsureAffectationAsync(ApplicationDbContext context, int classeId, int matiereId, int enseignantId)
    {
        var exists = await context.Affectations.AnyAsync(a => a.ClasseId == classeId && a.MatiereId == matiereId);
        if (!exists)
        {
            context.Affectations.Add(new Affectation { ClasseId = classeId, MatiereId = matiereId, EnseignantId = enseignantId });
        }
    }

    private static async Task EnsureNoteAsync(ApplicationDbContext context, int etudiantId, int matiereId, TypeEvaluation type, decimal valeur, int joursDepuisAujourdHui)
    {
        var exists = await context.Notes.AnyAsync(n => n.EtudiantId == etudiantId && n.MatiereId == matiereId && n.TypeEvaluation == type);
        if (!exists)
        {
            context.Notes.Add(new Note
            {
                EtudiantId = etudiantId,
                MatiereId = matiereId,
                TypeEvaluation = type,
                Valeur = valeur,
                DateEvaluation = DateTime.Today.AddDays(joursDepuisAujourdHui)
            });
        }
    }

    private static async Task EnsureAbsenceAsync(ApplicationDbContext context, int etudiantId, int matiereId, int joursDepuisAujourdHui, bool justifiee, string? motif)
    {
        var date = DateTime.Today.AddDays(joursDepuisAujourdHui);
        var exists = await context.Absences.AnyAsync(a => a.EtudiantId == etudiantId && a.MatiereId == matiereId && a.Date == date);
        if (!exists)
        {
            context.Absences.Add(new Absence
            {
                EtudiantId = etudiantId,
                MatiereId = matiereId,
                Date = date,
                Justifiee = justifiee,
                Motif = motif
            });
        }
    }
}
