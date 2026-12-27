using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OuhliIkram_MVC.Data;
using OuhliIkram_MVC.Entity;
using OuhliIkram_MVC.Models;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

public class EtudiantService : IEtudiantService
{
    private const string RoleEtudiant = "Etudiant";

    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public EtudiantService(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<PagedResult<EtudiantListItemViewModel>> GetAllAsync(string? search, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var query = _context.Etudiants.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var terme = search.Trim();
            query = query.Where(e => e.Nom.Contains(terme) || e.Prenom.Contains(terme) || e.Matricule.Contains(terme) || e.Email.Contains(terme));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(e => e.Nom).ThenBy(e => e.Prenom)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new EtudiantListItemViewModel
            {
                Id = e.Id,
                Matricule = e.Matricule,
                Nom = e.Nom,
                Prenom = e.Prenom,
                Email = e.Email,
                NomClasse = e.Classe.Nom,
                NombreNotes = e.Notes.Count,
                NombreAbsences = e.Absences.Count,
                ACompte = e.IdentityUserId != null
            })
            .ToListAsync();

        return PagedResult<EtudiantListItemViewModel>.Create(items, page, pageSize, total, search);
    }

    public async Task<EtudiantListItemViewModel?> GetListItemAsync(int id)
    {
        return await _context.Etudiants
            .Where(e => e.Id == id)
            .Select(e => new EtudiantListItemViewModel
            {
                Id = e.Id,
                Matricule = e.Matricule,
                Nom = e.Nom,
                Prenom = e.Prenom,
                Email = e.Email,
                NomClasse = e.Classe.Nom,
                NombreNotes = e.Notes.Count,
                NombreAbsences = e.Absences.Count,
                ACompte = e.IdentityUserId != null
            })
            .FirstOrDefaultAsync();
    }

    public async Task<EtudiantFormViewModel?> GetFormAsync(int id)
    {
        return await _context.Etudiants
            .Where(e => e.Id == id)
            .Select(e => new EtudiantFormViewModel
            {
                Id = e.Id,
                Matricule = e.Matricule,
                Nom = e.Nom,
                Prenom = e.Prenom,
                Email = e.Email,
                DateNaissance = e.DateNaissance,
                ClasseId = e.ClasseId
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<SelectListItem>> GetClassesSelectAsync()
    {
        return await _context.Classes
            .OrderBy(c => c.Nom)
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nom + " (" + c.Filiere.Nom + ")" })
            .ToListAsync();
    }

    public Task<bool> MatriculeExistsAsync(string matricule, int? excludeId = null)
    {
        return _context.Etudiants.AnyAsync(e => e.Matricule == matricule && e.Id != (excludeId ?? 0));
    }

    public async Task<bool> EmailTakenAsync(string email, int? excludeEtudiantId = null)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user is null)
        {
            return false;
        }

        if (excludeEtudiantId.HasValue)
        {
            var etudiant = await _context.Etudiants.FindAsync(excludeEtudiantId.Value);
            if (etudiant?.IdentityUserId == user.Id)
            {
                return false;
            }
        }

        return true;
    }

    public async Task<OperationResult> CreateAsync(EtudiantFormViewModel model)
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
        var roleResult = await _userManager.AddToRoleAsync(user, RoleEtudiant);
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            return OperationResult.Failure(
                "Attribution du rôle impossible : " + string.Join(" ", roleResult.Errors.Select(e => e.Description)));
        }

        // 3) Création de l'étudiant lié au compte.
        var etudiant = new Etudiant
        {
            Matricule = model.Matricule,
            Nom = model.Nom,
            Prenom = model.Prenom,
            Email = model.Email,
            DateNaissance = model.DateNaissance,
            ClasseId = model.ClasseId,
            IdentityUserId = user.Id
        };

        try
        {
            _context.Etudiants.Add(etudiant);
            await _context.SaveChangesAsync();
        }
        catch
        {
            // Rollback : on ne laisse pas de compte orphelin.
            await _userManager.DeleteAsync(user);
            return OperationResult.Failure("Enregistrement de l'étudiant impossible.");
        }

        return OperationResult.Success();
    }

    public async Task<OperationResult> UpdateAsync(EtudiantFormViewModel model)
    {
        var etudiant = await _context.Etudiants.FindAsync(model.Id);
        if (etudiant is null)
        {
            return OperationResult.Failure("Étudiant introuvable.");
        }

        // Synchroniser l'email du compte Identity s'il a changé.
        if (!string.IsNullOrEmpty(etudiant.IdentityUserId) && etudiant.Email != model.Email)
        {
            var user = await _userManager.FindByIdAsync(etudiant.IdentityUserId);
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

        etudiant.Matricule = model.Matricule;
        etudiant.Nom = model.Nom;
        etudiant.Prenom = model.Prenom;
        etudiant.Email = model.Email;
        etudiant.DateNaissance = model.DateNaissance;
        etudiant.ClasseId = model.ClasseId;

        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var etudiant = await _context.Etudiants.FindAsync(id);
        if (etudiant is null)
        {
            return OperationResult.Failure("Étudiant introuvable.");
        }

        var nombreNotes = await _context.Notes.CountAsync(n => n.EtudiantId == id);
        var nombreAbsences = await _context.Absences.CountAsync(a => a.EtudiantId == id);
        if (nombreNotes > 0 || nombreAbsences > 0)
        {
            return OperationResult.Failure(
                $"Suppression impossible : cet étudiant a {nombreNotes} note(s) et {nombreAbsences} absence(s). Supprimez-les d'abord.");
        }

        // Supprimer le compte Identity associé : pas de compte orphelin.
        if (!string.IsNullOrEmpty(etudiant.IdentityUserId))
        {
            var user = await _userManager.FindByIdAsync(etudiant.IdentityUserId);
            if (user is not null)
            {
                var deleteResult = await _userManager.DeleteAsync(user);
                if (!deleteResult.Succeeded)
                {
                    return OperationResult.Failure("Suppression du compte utilisateur impossible.");
                }
            }
        }

        _context.Etudiants.Remove(etudiant);
        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }
}
