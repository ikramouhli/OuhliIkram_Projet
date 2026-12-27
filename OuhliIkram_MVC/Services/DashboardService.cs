using Microsoft.EntityFrameworkCore;
using OuhliIkram_MVC.Data;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

public class DashboardService : IDashboardService
{
    private readonly ApplicationDbContext _context;

    public DashboardService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardAdminViewModel> GetStatistiquesAsync()
    {
        return new DashboardAdminViewModel
        {
            NombreFilieres = await _context.Filieres.CountAsync(),
            NombreClasses = await _context.Classes.CountAsync(),
            NombreMatieres = await _context.Matieres.CountAsync(),
            NombreEtudiants = await _context.Etudiants.CountAsync(),
            NombreEnseignants = await _context.Enseignants.CountAsync(),
            NombreAffectations = await _context.Affectations.CountAsync(),
            NombreNotes = await _context.Notes.CountAsync(),
            NombreAbsences = await _context.Absences.CountAsync()
        };
    }
}
