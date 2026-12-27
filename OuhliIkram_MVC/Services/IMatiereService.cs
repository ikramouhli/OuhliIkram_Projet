using OuhliIkram_MVC.Models;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

/// <summary>
/// Logique applicative liée aux matières.
/// </summary>
public interface IMatiereService
{
    Task<PagedResult<MatiereListItemViewModel>> GetAllAsync(string? search, int page, int pageSize);

    Task<MatiereListItemViewModel?> GetListItemAsync(int id);

    Task<MatiereFormViewModel?> GetFormAsync(int id);

    Task<bool> CodeExistsAsync(string code, int? excludeId = null);

    Task<OperationResult> CreateAsync(MatiereFormViewModel model);

    Task<OperationResult> UpdateAsync(MatiereFormViewModel model);

    Task<OperationResult> DeleteAsync(int id);
}
