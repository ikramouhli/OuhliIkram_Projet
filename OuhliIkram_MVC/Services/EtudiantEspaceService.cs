using Microsoft.EntityFrameworkCore;
using OuhliIkram_MVC.Data;
using OuhliIkram_MVC.Entity;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

public class EtudiantEspaceService : IEtudiantEspaceService
{
    private readonly ApplicationDbContext _context;

    public EtudiantEspaceService(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<Etudiant?> GetEtudiantAsync(string userId)
    {
        return _context.Etudiants
            .Include(e => e.Classe)
            .FirstOrDefaultAsync(e => e.IdentityUserId == userId);
    }

    public async Task<List<NoteEtudiantViewModel>> GetNotesAsync(string userId)
    {
        var etudiant = await GetEtudiantAsync(userId);
        if (etudiant is null)
        {
            return new List<NoteEtudiantViewModel>();
        }

        return await _context.Notes
            .Where(n => n.EtudiantId == etudiant.Id)
            .OrderBy(n => n.Matiere.Nom).ThenByDescending(n => n.DateEvaluation)
            .Select(n => new NoteEtudiantViewModel
            {
                NomMatiere = n.Matiere.Nom,
                Coefficient = n.Matiere.Coefficient,
                Valeur = n.Valeur,
                DateEvaluation = n.DateEvaluation,
                TypeEvaluation = n.TypeEvaluation
            })
            .ToListAsync();
    }

    public async Task<List<AbsenceEtudiantViewModel>> GetAbsencesAsync(string userId)
    {
        var etudiant = await GetEtudiantAsync(userId);
        if (etudiant is null)
        {
            return new List<AbsenceEtudiantViewModel>();
        }

        return await _context.Absences
            .Where(a => a.EtudiantId == etudiant.Id)
            .OrderByDescending(a => a.Date)
            .Select(a => new AbsenceEtudiantViewModel
            {
                NomMatiere = a.Matiere.Nom,
                Date = a.Date,
                Justifiee = a.Justifiee,
                Motif = a.Motif
            })
            .ToListAsync();
    }

    public async Task<BulletinViewModel?> GetBulletinAsync(string userId)
    {
        var etudiant = await GetEtudiantAsync(userId);
        if (etudiant is null)
        {
            return null;
        }

        // Notes projetées puis regroupées par matière.
        var notes = await _context.Notes
            .Where(n => n.EtudiantId == etudiant.Id)
            .Select(n => new
            {
                n.MatiereId,
                Matiere = n.Matiere.Nom,
                n.Matiere.Coefficient,
                n.Valeur
            })
            .ToListAsync();

        var moyennesParMatiere = notes
            .GroupBy(n => new { n.MatiereId, n.Matiere, n.Coefficient })
            .Select(g => new MoyenneMatiereViewModel
            {
                NomMatiere = g.Key.Matiere,
                Coefficient = g.Key.Coefficient,
                NombreNotes = g.Count(),
                Moyenne = Math.Round(g.Average(n => n.Valeur), 2, MidpointRounding.AwayFromZero)
            })
            .OrderBy(m => m.NomMatiere)
            .ToList();

        // Moyenne générale pondérée : somme(moyenne_matière * coefficient) / somme(coefficients).
        decimal? moyenneGenerale = null;
        var sommeCoefficients = moyennesParMatiere.Sum(m => m.Coefficient);
        if (sommeCoefficients > 0)
        {
            var sommePonderee = moyennesParMatiere.Sum(m => m.Moyenne!.Value * m.Coefficient);
            moyenneGenerale = Math.Round(sommePonderee / sommeCoefficients, 2, MidpointRounding.AwayFromZero);
        }

        var absences = await _context.Absences
            .Where(a => a.EtudiantId == etudiant.Id)
            .Select(a => new { a.Justifiee })
            .ToListAsync();

        return new BulletinViewModel
        {
            NomComplet = etudiant.Nom + " " + etudiant.Prenom,
            Matricule = etudiant.Matricule,
            NomClasse = etudiant.Classe.Nom,
            MoyennesParMatiere = moyennesParMatiere,
            MoyenneGenerale = moyenneGenerale,
            NombreAbsences = absences.Count,
            NombreAbsencesNonJustifiees = absences.Count(a => !a.Justifiee)
        };
    }
}
