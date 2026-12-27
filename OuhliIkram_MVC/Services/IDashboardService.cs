using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

/// <summary>
/// Fournit les statistiques globales pour le tableau de bord Administrateur.
/// </summary>
public interface IDashboardService
{
    Task<DashboardAdminViewModel> GetStatistiquesAsync();
}
