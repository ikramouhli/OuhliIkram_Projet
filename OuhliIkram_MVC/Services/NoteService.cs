using Microsoft.EntityFrameworkCore;
using OuhliIkram_MVC.Data;
using OuhliIkram_MVC.Entity;
using OuhliIkram_MVC.Models;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

public class NoteService : INoteService
{
    private readonly ApplicationDbContext _context;
    private readonly IEnseignantEspaceService _espace;

    public NoteService(ApplicationDbContext context, IEnseignantEspaceService espace)
    {
        _context = context;
        _espace = espace;
    }

    public async Task<List<NoteListItemViewModel>> GetNotesAsync(string userId, int affectationId)
    {
        var affectation = await _espace.ResolveOwnedAffectationAsync(userId, affectationId);
        if (affectation is null)
        {
            return new List<NoteListItemViewModel>();
        }

        return await _context.Notes
            .Where(n => n.MatiereId == affectation.MatiereId && n.Etudiant.ClasseId == affectation.ClasseId)
            .OrderBy(n => n.Etudiant.Nom).ThenBy(n => n.Etudiant.Prenom)
            .Select(n => new NoteListItemViewModel
            {
                Id = n.Id,
                Matricule = n.Etudiant.Matricule,
                NomEtudiant = n.Etudiant.Nom + " " + n.Etudiant.Prenom,
                Valeur = n.Valeur,
                DateEvaluation = n.DateEvaluation,
                TypeEvaluation = n.TypeEvaluation
            })
            .ToListAsync();
    }

    public async Task<NoteFormViewModel?> GetFormAsync(string userId, int noteId)
    {
        var note = await _context.Notes
            .Include(n => n.Etudiant)
            .FirstOrDefaultAsync(n => n.Id == noteId);
        if (note is null)
        {
            return null;
        }

        // Contrôle d'appartenance : la note doit relever d'une affectation de l'enseignant.
        var affectation = await _espace.ResolveOwnedAffectationAsync(userId, note.MatiereId, note.Etudiant.ClasseId);
        if (affectation is null)
        {
            return null;
        }

        return new NoteFormViewModel
        {
            Id = note.Id,
            AffectationId = affectation.Id,
            EtudiantId = note.EtudiantId,
            Valeur = note.Valeur,
            DateEvaluation = note.DateEvaluation,
            TypeEvaluation = note.TypeEvaluation
        };
    }

    public async Task<OperationResult> CreateAsync(string userId, NoteFormViewModel model)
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

        var note = new Note
        {
            Valeur = model.Valeur,
            DateEvaluation = model.DateEvaluation!.Value,
            TypeEvaluation = model.TypeEvaluation,
            EtudiantId = etudiant.Id,
            MatiereId = affectation.MatiereId
        };

        _context.Notes.Add(note);
        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }

    public async Task<OperationResult> UpdateAsync(string userId, NoteFormViewModel model)
    {
        var note = await _context.Notes
            .Include(n => n.Etudiant)
            .FirstOrDefaultAsync(n => n.Id == model.Id);
        if (note is null)
        {
            return OperationResult.Failure("Note introuvable.");
        }

        var affectation = await _espace.ResolveOwnedAffectationAsync(userId, note.MatiereId, note.Etudiant.ClasseId);
        if (affectation is null)
        {
            return OperationResult.Failure("Accès refusé : vous ne pouvez pas modifier cette note.");
        }

        var etudiant = await _context.Etudiants.FirstOrDefaultAsync(e => e.Id == model.EtudiantId);
        if (etudiant is null || etudiant.ClasseId != affectation.ClasseId)
        {
            return OperationResult.Failure("Cet étudiant n'appartient pas à la classe sélectionnée.");
        }

        note.Valeur = model.Valeur;
        note.DateEvaluation = model.DateEvaluation!.Value;
        note.TypeEvaluation = model.TypeEvaluation;
        note.EtudiantId = etudiant.Id;
        note.MatiereId = affectation.MatiereId;

        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAsync(string userId, int noteId)
    {
        var note = await _context.Notes
            .Include(n => n.Etudiant)
            .FirstOrDefaultAsync(n => n.Id == noteId);
        if (note is null)
        {
            return OperationResult.Failure("Note introuvable.");
        }

        var affectation = await _espace.ResolveOwnedAffectationAsync(userId, note.MatiereId, note.Etudiant.ClasseId);
        if (affectation is null)
        {
            return OperationResult.Failure("Accès refusé : vous ne pouvez pas supprimer cette note.");
        }

        _context.Notes.Remove(note);
        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }
}
