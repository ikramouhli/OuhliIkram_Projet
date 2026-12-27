using Microsoft.EntityFrameworkCore;
using OuhliIkram_MVC.Data;
using OuhliIkram_MVC.Entity;
using OuhliIkram_MVC.Models;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

public class FiliereService : IFiliereService
{
    private readonly ApplicationDbContext _context;

    public FiliereService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<FiliereListItemViewModel>> GetAllAsync()
    {
        return await _context.Filieres
            .OrderBy(f => f.Nom)
            .Select(f => new FiliereListItemViewModel
            {
                Id = f.Id,
                Nom = f.Nom,
                Code = f.Code,
                Description = f.Description,
                NombreClasses = f.Classes.Count
            })
            .ToListAsync();
    }

    public async Task<FiliereListItemViewModel?> GetListItemAsync(int id)
    {
        return await _context.Filieres
            .Where(f => f.Id == id)
            .Select(f => new FiliereListItemViewModel
            {
                Id = f.Id,
                Nom = f.Nom,
                Code = f.Code,
                Description = f.Description,
                NombreClasses = f.Classes.Count
            })
            .FirstOrDefaultAsync();
    }

    public async Task<FiliereFormViewModel?> GetFormAsync(int id)
    {
        return await _context.Filieres
            .Where(f => f.Id == id)
            .Select(f => new FiliereFormViewModel
            {
                Id = f.Id,
                Nom = f.Nom,
                Code = f.Code,
                Description = f.Description
            })
            .FirstOrDefaultAsync();
    }

    public Task<bool> CodeExistsAsync(string code, int? excludeId = null)
    {
        return _context.Filieres.AnyAsync(f => f.Code == code && f.Id != (excludeId ?? 0));
    }

    public async Task<OperationResult> CreateAsync(FiliereFormViewModel model)
    {
        var filiere = new Filiere
        {
            Nom = model.Nom,
            Code = model.Code,
            Description = model.Description
        };

        _context.Filieres.Add(filiere);
        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }

    public async Task<OperationResult> UpdateAsync(FiliereFormViewModel model)
    {
        var filiere = await _context.Filieres.FindAsync(model.Id);
        if (filiere is null)
        {
            return OperationResult.Failure("Filière introuvable.");
        }

        filiere.Nom = model.Nom;
        filiere.Code = model.Code;
        filiere.Description = model.Description;

        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var filiere = await _context.Filieres.FindAsync(id);
        if (filiere is null)
        {
            return OperationResult.Failure("Filière introuvable.");
        }

        var nombreClasses = await _context.Classes.CountAsync(c => c.FiliereId == id);
        if (nombreClasses > 0)
        {
            return OperationResult.Failure(
                $"Suppression impossible : {nombreClasses} classe(s) sont rattachées à cette filière. Supprimez-les d'abord.");
        }

        _context.Filieres.Remove(filiere);
        await _context.SaveChangesAsync();
        return OperationResult.Success();
    }
}
