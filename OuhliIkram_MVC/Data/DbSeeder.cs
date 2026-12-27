using Microsoft.AspNetCore.Identity;

namespace OuhliIkram_MVC.Data;

/// <summary>
/// Données initiales : création des rôles et du compte Administrateur.
/// Le mot de passe de l'Admin n'est jamais codé en dur : il est lu dans
/// la configuration (user-secrets en développement).
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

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

        if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
        {
            return;
        }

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
            if (!result.Succeeded)
            {
                return;
            }
        }

        if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
}
