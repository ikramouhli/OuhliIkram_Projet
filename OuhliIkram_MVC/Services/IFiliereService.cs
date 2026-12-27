using OuhliIkram_MVC.Models;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

/// <summary>
/// Logique applicative liée aux filières.
/// </summary>
public interface IFiliereService
{
    Task<PagedResult<FiliereListItemViewModel>> GetAllAsync(string? search, int page, int pageSize);

    Task<FiliereListItemViewModel?> GetListItemAsync(int id);

    Task<FiliereFormViewModel?> GetFormAsync(int id);

    Task<bool> CodeExistsAsync(string code, int? excludeId = null);

    Task<OperationResult> CreateAsync(FiliereFormViewModel model);

    Task<OperationResult> UpdateAsync(FiliereFormViewModel model);

    Task<OperationResult> DeleteAsync(int id);
}
