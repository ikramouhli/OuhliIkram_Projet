using OuhliIkram_MVC.Models;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

/// <summary>
/// Gestion des absences côté Enseignant (accès limité à ses classes et matières).
/// </summary>
public interface IAbsenceService
{
    Task<List<AbsenceListItemViewModel>> GetAbsencesAsync(string userId, int affectationId);

    Task<AbsenceFormViewModel?> GetFormAsync(string userId, int absenceId);

    Task<OperationResult> CreateAsync(string userId, AbsenceFormViewModel model);

    Task<OperationResult> UpdateAsync(string userId, AbsenceFormViewModel model);

    Task<OperationResult> DeleteAsync(string userId, int absenceId);
}
