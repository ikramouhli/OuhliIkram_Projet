using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OuhliIkram_MVC.Data;
using OuhliIkram_MVC.Entity;
using OuhliIkram_MVC.Models;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

public class ClasseService : IClasseService
{
    private readonly ApplicationDbContext _context;

    public ClasseService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<ClasseListItemViewModel>> GetAllAsync(string? search, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;

        var query = _context.Classes.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var terme = search.Trim();
            query = query.Where(c => c.Nom.Contains(terme) || c.Niveau.Contains(terme) || c.Filiere.Nom.Contains(terme));
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(c => c.Nom)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new ClasseListItemViewModel
            {
                Id = c.Id,
                Nom = c.Nom,
                Niveau = c.Niveau,
                NomFiliere = c.Filiere.Nom,
                NombreEtudiants = c.Etudiants.Count,
                NombreAffectations = c.Affectations.Count
            })
            .ToListAsync();

        return PagedResult<ClasseListItemViewModel>.Create(items, page, pageSize, total, search);
    }

    public async Task<ClasseListItemViewModel?> GetListItemAsync(int id)
    {
        return await _context.Classes
            .Where(c => c.Id == id)
            .Select(c => new ClasseListItemViewModel
            {
                Id = c.Id,
                Nom = c.Nom,
                Niveau = c.Niveau,
                NomFiliere = c.Filiere.Nom,
                NombreEtudiants = c.Etudiants.Count,
                NombreAffectations = c.Affectations.Count
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ClasseFormViewModel?> GetFormAsync(int id)
    {
        return await _context.Classes
            .Where(c => c.Id == id)
            .Select(c => new ClasseFormViewModel
            {
                Id = c.Id,
                Nom = c.Nom,
                Niveau = c.Niveau,
                FiliereId = c.FiliereId
            })
            .FirstOrDefaultAsync();
    }

    public async Task<List<SelectListItem>> GetFilieresSelectAsync()
    {
        return await _context.Filieres
            .OrderBy(f => f.Nom)
            .Select(f => new SelectListItem { Value = f.Id.ToString(), Text = f.Nom })
            .ToListAsync();
    }

    public Task<bool> FiliereExistsAsync(int filiereId)
    {
        return _context.Filieres.AnyAsync(f => f.Id == filiereId);
    }

    public async Task<OperationResult> CreateAsync(ClasseFormViewModel model)
    {
        var classe = new Classe
        {
            Nom = model.Nom,
            Niveau = model.Niveau,
            FiliereId = model.FiliereId
        };

        _context.Classes.Add(classe);
        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }

    public async Task<OperationResult> UpdateAsync(ClasseFormViewModel model)
    {
        var classe = await _context.Classes.FindAsync(model.Id);
        if (classe is null)
        {
            return OperationResult.Failure("Classe introuvable.");
        }

        classe.Nom = model.Nom;
        classe.Niveau = model.Niveau;
        classe.FiliereId = model.FiliereId;

        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var classe = await _context.Classes.FindAsync(id);
        if (classe is null)
        {
            return OperationResult.Failure("Classe introuvable.");
        }

        var nombreEtudiants = await _context.Etudiants.CountAsync(e => e.ClasseId == id);
        var nombreAffectations = await _context.Affectations.CountAsync(a => a.ClasseId == id);

        if (nombreEtudiants > 0 || nombreAffectations > 0)
        {
            return OperationResult.Failure(
                $"Suppression impossible : cette classe contient {nombreEtudiants} étudiant(s) et {nombreAffectations} affectation(s). Supprimez-les d'abord.");
        }

        _context.Classes.Remove(classe);
        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }
}
