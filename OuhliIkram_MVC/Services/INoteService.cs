using OuhliIkram_MVC.Models;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

/// <summary>
/// Gestion des notes côté Enseignant (accès limité à ses classes et matières).
/// </summary>
public interface INoteService
{
    Task<List<NoteListItemViewModel>> GetNotesAsync(string userId, int affectationId);

    Task<NoteFormViewModel?> GetFormAsync(string userId, int noteId);

    Task<OperationResult> CreateAsync(string userId, NoteFormViewModel model);

    Task<OperationResult> UpdateAsync(string userId, NoteFormViewModel model);

    Task<OperationResult> DeleteAsync(string userId, int noteId);
}
