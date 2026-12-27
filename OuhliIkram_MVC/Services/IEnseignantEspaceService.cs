using Microsoft.AspNetCore.Mvc.Rendering;
using OuhliIkram_MVC.Entity;

namespace OuhliIkram_MVC.Services;

/// <summary>
/// Contexte de l'enseignant connecté : résolution de l'enseignant,
/// de ses affectations (classes + matières) et contrôle d'appartenance.
/// </summary>
public interface IEnseignantEspaceService
{
    /// <summary>Récupère l'enseignant lié au compte Identity connecté.</summary>
    Task<Enseignant?> GetEnseignantAsync(string userId);

    /// <summary>Liste des affectations (classe + matière) de l'enseignant.</summary>
    Task<List<ViewModels.AffectationEnseignantListItemViewModel>> GetMesAffectationsAsync(string userId);

    /// <summary>Retourne l'affectation si elle appartient bien à l'enseignant, sinon null.</summary>
    Task<Affectation?> ResolveOwnedAffectationAsync(string userId, int affectationId);

    /// <summary>Retourne l'affectation (matière + classe) si elle appartient à l'enseignant, sinon null.</summary>
    Task<Affectation?> ResolveOwnedAffectationAsync(string userId, int matiereId, int classeId);

    /// <summary>Étudiants d'une classe (liste déroulante).</summary>
    Task<List<SelectListItem>> GetEtudiantsSelectAsync(int classeId);
}
