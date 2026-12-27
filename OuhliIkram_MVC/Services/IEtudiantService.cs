using Microsoft.AspNetCore.Mvc.Rendering;
using OuhliIkram_MVC.Models;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

/// <summary>
/// Logique applicative liée aux étudiants (incluant la création/suppression du compte Identity).
/// </summary>
public interface IEtudiantService
{
    Task<List<EtudiantListItemViewModel>> GetAllAsync();

    Task<EtudiantListItemViewModel?> GetListItemAsync(int id);

    Task<EtudiantFormViewModel?> GetFormAsync(int id);

    Task<List<SelectListItem>> GetClassesSelectAsync();

    Task<bool> MatriculeExistsAsync(string matricule, int? excludeId = null);

    Task<bool> EmailTakenAsync(string email, int? excludeEtudiantId = null);

    Task<OperationResult> CreateAsync(EtudiantFormViewModel model);

    Task<OperationResult> UpdateAsync(EtudiantFormViewModel model);

    Task<OperationResult> DeleteAsync(int id);
}
