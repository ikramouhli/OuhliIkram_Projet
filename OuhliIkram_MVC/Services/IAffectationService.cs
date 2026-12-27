using Microsoft.AspNetCore.Mvc.Rendering;
using OuhliIkram_MVC.Models;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

/// <summary>
/// Logique applicative liée aux affectations (classe + matière + enseignant).
/// </summary>
public interface IAffectationService
{
    Task<PagedResult<AffectationListItemViewModel>> GetAllAsync(string? search, int page, int pageSize);

    Task<AffectationListItemViewModel?> GetListItemAsync(int id);

    Task<AffectationFormViewModel?> GetFormAsync(int id);

    Task<List<SelectListItem>> GetClassesSelectAsync();

    Task<List<SelectListItem>> GetMatieresSelectAsync();

    Task<List<SelectListItem>> GetEnseignantsSelectAsync();

    Task<bool> AffectationExistsAsync(int classeId, int matiereId, int? excludeId = null);

    Task<OperationResult> CreateAsync(AffectationFormViewModel model);

    Task<OperationResult> UpdateAsync(AffectationFormViewModel model);

    Task<OperationResult> DeleteAsync(int id);
}
