using Microsoft.EntityFrameworkCore;
using OuhliIkram_MVC.Data;
using OuhliIkram_MVC.Entity;
using OuhliIkram_MVC.Models;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

public class AbsenceService : IAbsenceService
{
    private readonly ApplicationDbContext _context;
    private readonly IEnseignantEspaceService _espace;

    public AbsenceService(ApplicationDbContext context, IEnseignantEspaceService espace)
    {
        _context = context;
        _espace = espace;
    }

    public async Task<List<AbsenceListItemViewModel>> GetAbsencesAsync(string userId, int affectationId)
    {
        var affectation = await _espace.ResolveOwnedAffectationAsync(userId, affectationId);
        if (affectation is null)
        {
            return new List<AbsenceListItemViewModel>();
        }

        return await _context.Absences
            .Where(a => a.MatiereId == affectation.MatiereId && a.Etudiant.ClasseId == affectation.ClasseId)
            .OrderByDescending(a => a.Date)
            .Select(a => new AbsenceListItemViewModel
            {
                Id = a.Id,
                Matricule = a.Etudiant.Matricule,
                NomEtudiant = a.Etudiant.Nom + " " + a.Etudiant.Prenom,
                Date = a.Date,
                Justifiee = a.Justifiee,
                Motif = a.Motif
            })
            .ToListAsync();
    }

    public async Task<AbsenceFormViewModel?> GetFormAsync(string userId, int absenceId)
    {
        var absence = await _context.Absences
            .Include(a => a.Etudiant)
            .FirstOrDefaultAsync(a => a.Id == absenceId);
        if (absence is null)
        {
            return null;
        }

        // Contrôle d'appartenance : l'absence doit relever d'une affectation de l'enseignant.
        var affectation = await _espace.ResolveOwnedAffectationAsync(userId, absence.MatiereId, absence.Etudiant.ClasseId);
        if (affectation is null)
        {
            return null;
        }

        return new AbsenceFormViewModel
        {
            Id = absence.Id,
            AffectationId = affectation.Id,
            EtudiantId = absence.EtudiantId,
            Date = absence.Date,
            Justifiee = absence.Justifiee,
            Motif = absence.Motif
        };
    }

    public async Task<OperationResult> CreateAsync(string userId, AbsenceFormViewModel model)
    {
        var affectation = await _espace.ResolveOwnedAffectationAsync(userId, model.AffectationId);
        if (affectation is null)
        {
            return OperationResult.Failure("Accès refusé : cette matière ne vous est pas affectée dans cette classe.");
        }

        var etudiant = await _context.Etudiants.FirstOrDefaultAsync(e => e.Id == model.EtudiantId);
        if (etudiant is null || etudiant.ClasseId != affectation.ClasseId)
        {
            return OperationResult.Failure("Cet étudiant n'appartient pas à la classe sélectionnée.");
        }

        var absence = new Absence
        {
            Date = model.Date!.Value,
            Justifiee = model.Justifiee,
            Motif = model.Motif,
            EtudiantId = etudiant.Id,
            MatiereId = affectation.MatiereId
        };

        _context.Absences.Add(absence);
        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }

    public async Task<OperationResult> UpdateAsync(string userId, AbsenceFormViewModel model)
    {
        var absence = await _context.Absences
            .Include(a => a.Etudiant)
            .FirstOrDefaultAsync(a => a.Id == model.Id);
        if (absence is null)
        {
            return OperationResult.Failure("Absence introuvable.");
        }

        var affectation = await _espace.ResolveOwnedAffectationAsync(userId, absence.MatiereId, absence.Etudiant.ClasseId);
        if (affectation is null)
        {
            return OperationResult.Failure("Accès refusé : vous ne pouvez pas modifier cette absence.");
        }

        var etudiant = await _context.Etudiants.FirstOrDefaultAsync(e => e.Id == model.EtudiantId);
        if (etudiant is null || etudiant.ClasseId != affectation.ClasseId)
        {
            return OperationResult.Failure("Cet étudiant n'appartient pas à la classe sélectionnée.");
        }

        absence.Date = model.Date!.Value;
        absence.Justifiee = model.Justifiee;
        absence.Motif = model.Motif;
        absence.EtudiantId = etudiant.Id;
        absence.MatiereId = affectation.MatiereId;

        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAsync(string userId, int absenceId)
    {
        var absence = await _context.Absences
            .Include(a => a.Etudiant)
            .FirstOrDefaultAsync(a => a.Id == absenceId);
        if (absence is null)
        {
            return OperationResult.Failure("Absence introuvable.");
        }

        var affectation = await _espace.ResolveOwnedAffectationAsync(userId, absence.MatiereId, absence.Etudiant.ClasseId);
        if (affectation is null)
        {
            return OperationResult.Failure("Accès refusé : vous ne pouvez pas supprimer cette absence.");
        }

        _context.Absences.Remove(absence);
        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }
}
