using OuhliIkram_MVC.Models;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

/// <summary>
/// Logique applicative liée aux enseignants (incluant la création/suppression du compte Identity).
/// </summary>
public interface IEnseignantService
{
    Task<PagedResult<EnseignantListItemViewModel>> GetAllAsync(string? search, int page, int pageSize);

    Task<EnseignantListItemViewModel?> GetListItemAsync(int id);

    Task<EnseignantFormViewModel?> GetFormAsync(int id);

    Task<bool> EmailTakenAsync(string email, int? excludeEnseignantId = null);

    Task<OperationResult> CreateAsync(EnseignantFormViewModel model);

    Task<OperationResult> UpdateAsync(EnseignantFormViewModel model);

    Task<OperationResult> DeleteAsync(int id);
}
