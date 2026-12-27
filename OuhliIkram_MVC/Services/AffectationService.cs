using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OuhliIkram_MVC.Data;
using OuhliIkram_MVC.Entity;
using OuhliIkram_MVC.Models;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

public class AffectationService : IAffectationService
{
    private readonly ApplicationDbContext _context;

    public AffectationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<AffectationListItemViewModel>> GetAllAsync()
    {
        return await _context.Affectations
            .OrderBy(a => a.Classe.Nom).ThenBy(a => a.Matiere.Nom)
            .Select(a => new AffectationListItemViewModel
            {
                Id = a.Id,
                NomClasse = a.Classe.Nom,
                NomMatiere = a.Matiere.Nom,
                NomEnseignant = a.Enseignant.Nom + " " + a.Enseignant.Prenom
            })
            .ToListAsync();
    }

    public async Task<AffectationFormViewModel?> GetFormAsync(int id)
    {
        return await _context.Affectations
            .Where(a => a.Id == id)
            .Select(a => new AffectationFormViewModel
            {
                Id = a.Id,
                ClasseId = a.ClasseId,
                MatiereId = a.MatiereId,
                EnseignantId = a.EnseignantId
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

    public async Task<List<SelectListItem>> GetMatieresSelectAsync()
    {
        return await _context.Matieres
            .OrderBy(m => m.Nom)
            .Select(m => new SelectListItem { Value = m.Id.ToString(), Text = m.Nom })
            .ToListAsync();
    }

    public async Task<List<SelectListItem>> GetEnseignantsSelectAsync()
    {
        return await _context.Enseignants
            .OrderBy(e => e.Nom).ThenBy(e => e.Prenom)
            .Select(e => new SelectListItem { Value = e.Id.ToString(), Text = e.Nom + " " + e.Prenom })
            .ToListAsync();
    }

    public Task<bool> AffectationExistsAsync(int classeId, int matiereId, int? excludeId = null)
    {
        return _context.Affectations.AnyAsync(a =>
            a.ClasseId == classeId && a.MatiereId == matiereId && a.Id != (excludeId ?? 0));
    }

    public async Task<OperationResult> CreateAsync(AffectationFormViewModel model)
    {
        if (await AffectationExistsAsync(model.ClasseId, model.MatiereId))
        {
            return OperationResult.Failure(
                "Cette matière a déjà un enseignant dans cette classe. Modifiez l'affectation existante au lieu d'en créer une nouvelle.");
        }

        var affectation = new Affectation
        {
            ClasseId = model.ClasseId,
            MatiereId = model.MatiereId,
            EnseignantId = model.EnseignantId
        };

        _context.Affectations.Add(affectation);
        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }

    public async Task<OperationResult> UpdateAsync(AffectationFormViewModel model)
    {
        var affectation = await _context.Affectations.FindAsync(model.Id);
        if (affectation is null)
        {
            return OperationResult.Failure("Affectation introuvable.");
        }

        if (await AffectationExistsAsync(model.ClasseId, model.MatiereId, model.Id))
        {
            return OperationResult.Failure(
                "Cette matière a déjà un enseignant dans cette classe.");
        }

        affectation.ClasseId = model.ClasseId;
        affectation.MatiereId = model.MatiereId;
        affectation.EnseignantId = model.EnseignantId;

        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var affectation = await _context.Affectations.FindAsync(id);
        if (affectation is null)
        {
            return OperationResult.Failure("Affectation introuvable.");
        }

        _context.Affectations.Remove(affectation);
        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }
}
