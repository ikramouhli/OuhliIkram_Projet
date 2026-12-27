using Microsoft.EntityFrameworkCore;
using OuhliIkram_MVC.Data;
using OuhliIkram_MVC.Entity;
using OuhliIkram_MVC.Models;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

public class MatiereService : IMatiereService
{
    private readonly ApplicationDbContext _context;

    public MatiereService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<MatiereListItemViewModel>> GetAllAsync()
    {
        return await _context.Matieres
            .OrderBy(m => m.Nom)
            .Select(m => new MatiereListItemViewModel
            {
                Id = m.Id,
                Nom = m.Nom,
                Code = m.Code,
                Coefficient = m.Coefficient,
                NombreAffectations = m.Affectations.Count,
                NombreNotes = m.Notes.Count,
                NombreAbsences = m.Absences.Count
            })
            .ToListAsync();
    }

    public async Task<MatiereListItemViewModel?> GetListItemAsync(int id)
    {
        return await _context.Matieres
            .Where(m => m.Id == id)
            .Select(m => new MatiereListItemViewModel
            {
                Id = m.Id,
                Nom = m.Nom,
                Code = m.Code,
                Coefficient = m.Coefficient,
                NombreAffectations = m.Affectations.Count,
                NombreNotes = m.Notes.Count,
                NombreAbsences = m.Absences.Count
            })
            .FirstOrDefaultAsync();
    }

    public async Task<MatiereFormViewModel?> GetFormAsync(int id)
    {
        return await _context.Matieres
            .Where(m => m.Id == id)
            .Select(m => new MatiereFormViewModel
            {
                Id = m.Id,
                Nom = m.Nom,
                Code = m.Code,
                Coefficient = m.Coefficient
            })
            .FirstOrDefaultAsync();
    }

    public Task<bool> CodeExistsAsync(string code, int? excludeId = null)
    {
        return _context.Matieres.AnyAsync(m => m.Code == code && m.Id != (excludeId ?? 0));
    }

    public async Task<OperationResult> CreateAsync(MatiereFormViewModel model)
    {
        var matiere = new Matiere
        {
            Nom = model.Nom,
            Code = model.Code,
            Coefficient = model.Coefficient
        };

        _context.Matieres.Add(matiere);
        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }

    public async Task<OperationResult> UpdateAsync(MatiereFormViewModel model)
    {
        var matiere = await _context.Matieres.FindAsync(model.Id);
        if (matiere is null)
        {
            return OperationResult.Failure("Matière introuvable.");
        }

        matiere.Nom = model.Nom;
        matiere.Code = model.Code;
        matiere.Coefficient = model.Coefficient;

        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var matiere = await _context.Matieres.FindAsync(id);
        if (matiere is null)
        {
            return OperationResult.Failure("Matière introuvable.");
        }

        var nombreAffectations = await _context.Affectations.CountAsync(a => a.MatiereId == id);
        var nombreNotes = await _context.Notes.CountAsync(n => n.MatiereId == id);
        var nombreAbsences = await _context.Absences.CountAsync(a => a.MatiereId == id);

        if (nombreAffectations > 0 || nombreNotes > 0 || nombreAbsences > 0)
        {
            return OperationResult.Failure(
                $"Suppression impossible : cette matière est liée à {nombreAffectations} affectation(s), {nombreNotes} note(s) et {nombreAbsences} absence(s). Supprimez-les d'abord.");
        }

        _context.Matieres.Remove(matiere);
        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }
}
