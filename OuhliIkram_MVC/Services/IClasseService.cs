using Microsoft.AspNetCore.Mvc.Rendering;
using OuhliIkram_MVC.Models;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

/// <summary>
/// Logique applicative liée aux classes.
/// </summary>
public interface IClasseService
{
    Task<PagedResult<ClasseListItemViewModel>> GetAllAsync(string? search, int page, int pageSize);

    Task<ClasseListItemViewModel?> GetListItemAsync(int id);

    Task<ClasseFormViewModel?> GetFormAsync(int id);

    Task<List<SelectListItem>> GetFilieresSelectAsync();

    Task<bool> FiliereExistsAsync(int filiereId);

    Task<OperationResult> CreateAsync(ClasseFormViewModel model);

    Task<OperationResult> UpdateAsync(ClasseFormViewModel model);

    Task<OperationResult> DeleteAsync(int id);
}
