using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OuhliIkram_MVC.Data;
using OuhliIkram_MVC.Entity;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

public class EnseignantEspaceService : IEnseignantEspaceService
{
    private readonly ApplicationDbContext _context;

    public EnseignantEspaceService(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<Enseignant?> GetEnseignantAsync(string userId)
    {
        return _context.Enseignants.FirstOrDefaultAsync(e => e.IdentityUserId == userId);
    }

    public async Task<List<AffectationEnseignantListItemViewModel>> GetMesAffectationsAsync(string userId)
    {
        var enseignant = await GetEnseignantAsync(userId);
        if (enseignant is null)
        {
            return new List<AffectationEnseignantListItemViewModel>();
        }

        return await _context.Affectations
            .Where(a => a.EnseignantId == enseignant.Id)
            .OrderBy(a => a.Classe.Nom).ThenBy(a => a.Matiere.Nom)
            .Select(a => new AffectationEnseignantListItemViewModel
            {
                AffectationId = a.Id,
                NomClasse = a.Classe.Nom,
                NomMatiere = a.Matiere.Nom,
                NombreEtudiants = a.Classe.Etudiants.Count
            })
            .ToListAsync();
    }

    public async Task<Affectation?> ResolveOwnedAffectationAsync(string userId, int affectationId)
    {
        var enseignant = await GetEnseignantAsync(userId);
        if (enseignant is null)
        {
            return null;
        }

        return await _context.Affectations
            .Include(a => a.Classe)
            .Include(a => a.Matiere)
            .FirstOrDefaultAsync(a => a.Id == affectationId && a.EnseignantId == enseignant.Id);
    }

    public async Task<Affectation?> ResolveOwnedAffectationAsync(string userId, int matiereId, int classeId)
    {
        var enseignant = await GetEnseignantAsync(userId);
        if (enseignant is null)
        {
            return null;
        }

        return await _context.Affectations
            .Include(a => a.Classe)
            .Include(a => a.Matiere)
            .FirstOrDefaultAsync(a => a.MatiereId == matiereId && a.ClasseId == classeId && a.EnseignantId == enseignant.Id);
    }

    public async Task<List<SelectListItem>> GetEtudiantsSelectAsync(int classeId)
    {
        return await _context.Etudiants
            .Where(e => e.ClasseId == classeId)
            .OrderBy(e => e.Nom).ThenBy(e => e.Prenom)
            .Select(e => new SelectListItem
            {
                Value = e.Id.ToString(),
                Text = e.Matricule + " - " + e.Nom + " " + e.Prenom
            })
            .ToListAsync();
    }
}
