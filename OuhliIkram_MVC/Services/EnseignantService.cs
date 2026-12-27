using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OuhliIkram_MVC.Data;
using OuhliIkram_MVC.Entity;
using OuhliIkram_MVC.Models;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

public class EnseignantService : IEnseignantService
{
    private const string RoleEnseignant = "Enseignant";

    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public EnseignantService(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<PagedResult<EnseignantListItemViewModel>> GetAllAsync(string? search, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var query = _context.Enseignants.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var terme = search.Trim();
            query = query.Where(e => e.Nom.Contains(terme) || e.Prenom.Contains(terme) || e.Email.Contains(terme));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(e => e.Nom).ThenBy(e => e.Prenom)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new EnseignantListItemViewModel
            {
                Id = e.Id,
                Nom = e.Nom,
                Prenom = e.Prenom,
                Email = e.Email,
                Specialite = e.Specialite,
                NombreAffectations = e.Affectations.Count,
                ACompte = e.IdentityUserId != null
            })
            .ToListAsync();

        return PagedResult<EnseignantListItemViewModel>.Create(items, page, pageSize, total, search);
    }

    public async Task<EnseignantListItemViewModel?> GetListItemAsync(int id)
    {
        return await _context.Enseignants
            .Where(e => e.Id == id)
            .Select(e => new EnseignantListItemViewModel
            {
                Id = e.Id,
                Nom = e.Nom,
                Prenom = e.Prenom,
                Email = e.Email,
                Specialite = e.Specialite,
                NombreAffectations = e.Affectations.Count,
                ACompte = e.IdentityUserId != null
            })
            .FirstOrDefaultAsync();
    }

    public async Task<EnseignantFormViewModel?> GetFormAsync(int id)
    {
        return await _context.Enseignants
            .Where(e => e.Id == id)
            .Select(e => new EnseignantFormViewModel
            {
                Id = e.Id,
                Nom = e.Nom,
                Prenom = e.Prenom,
                Email = e.Email,
                Specialite = e.Specialite
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> EmailTakenAsync(string email, int? excludeEnseignantId = null)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return false;
        }

        if (excludeEnseignantId.HasValue)
        {
            var enseignant = await _context.Enseignants.FindAsync(excludeEnseignantId.Value);
            if (enseignant?.IdentityUserId == user.Id)
            {
                return false;
            }
        }

        return true;
    }

    public async Task<OperationResult> CreateAsync(EnseignantFormViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.MotDePasse))
        {
            return OperationResult.Failure("Le mot de passe temporaire est obligatoire.");
        }

        // 1) Création du compte Identity.
        var user = new IdentityUser
        {
            UserName = model.Email,
            Email = model.Email,
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(user, model.MotDePasse);
        if (!createResult.Succeeded)
        {
            return OperationResult.Failure(
                "Création du compte impossible : " + string.Join(" ", createResult.Errors.Select(e => e.Description)));
        }

        // 2) Attribution du rôle.
        var roleResult = await _userManager.AddToRoleAsync(user, RoleEnseignant);
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            return OperationResult.Failure(
                "Attribution du rôle impossible : " + string.Join(" ", roleResult.Errors.Select(e => e.Description)));
        }

        // 3) Création de l'enseignant lié au compte.
        var enseignant = new Enseignant
        {
            Nom = model.Nom,
            Prenom = model.Prenom,
            Email = model.Email,
            Specialite = model.Specialite,
            IdentityUserId = user.Id
        };

        try
        {
            _context.Enseignants.Add(enseignant);
            await _context.SaveChangesAsync();
        }
        catch
        {
            // Rollback : on ne laisse pas de compte orphelin.
            await _userManager.DeleteAsync(user);
            return OperationResult.Failure("Enregistrement de l'enseignant impossible.");
        }

        return OperationResult.Success();
    }

    public async Task<OperationResult> UpdateAsync(EnseignantFormViewModel model)
    {
        var enseignant = await _context.Enseignants.FindAsync(model.Id);
        if (enseignant is null)
        {
            return OperationResult.Failure("Enseignant introuvable.");
        }

        // Synchroniser l'email du compte Identity s'il a changé.
        if (!string.IsNullOrEmpty(enseignant.IdentityUserId) && enseignant.Email != model.Email)
        {
            var user = await _userManager.FindByIdAsync(enseignant.IdentityUserId);
            if (user is not null)
            {
                user.Email = model.Email;
                user.UserName = model.Email;

                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    return OperationResult.Failure(
                        "Mise à jour du compte impossible : " + string.Join(" ", updateResult.Errors.Select(e => e.Description)));
                }
            }
        }

        enseignant.Nom = model.Nom;
        enseignant.Prenom = model.Prenom;
        enseignant.Email = model.Email;
        enseignant.Specialite = model.Specialite;

        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var enseignant = await _context.Enseignants.FindAsync(id);
        if (enseignant is null)
        {
            return OperationResult.Failure("Enseignant introuvable.");
        }

        var nombreAffectations = await _context.Affectations.CountAsync(a => a.EnseignantId == id);
        if (nombreAffectations > 0)
        {
            return OperationResult.Failure(
                $"Suppression impossible : cet enseignant a {nombreAffectations} affectation(s). Supprimez-les d'abord.");
        }

        // Supprimer le compte Identity associé : pas de compte orphelin.
        if (!string.IsNullOrEmpty(enseignant.IdentityUserId))
        {
            var user = await _userManager.FindByIdAsync(enseignant.IdentityUserId);
            if (user is not null)
            {
                var deleteResult = await _userManager.DeleteAsync(user);
                if (!deleteResult.Succeeded)
                {
                    return OperationResult.Failure("Suppression du compte utilisateur impossible.");
                }
            }
        }

        _context.Enseignants.Remove(enseignant);
        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }
}
