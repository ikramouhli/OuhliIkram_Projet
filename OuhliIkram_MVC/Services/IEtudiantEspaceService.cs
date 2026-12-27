using OuhliIkram_MVC.Entity;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Services;

/// <summary>
/// Espace Étudiant en lecture seule : notes, absences et bulletin.
/// L'étudiant est identifié uniquement par son compte connecté (jamais par l'URL).
/// </summary>
public interface IEtudiantEspaceService
{
    /// <summary>Récupère l'étudiant lié au compte Identity connecté.</summary>
    Task<Etudiant?> GetEtudiantAsync(string userId);

    /// <summary>Bulletin : moyennes par matière et moyenne générale pondérée.</summary>
    Task<BulletinViewModel?> GetBulletinAsync(string userId);

    /// <summary>Notes de l'étudiant (lecture seule).</summary>
    Task<List<NoteEtudiantViewModel>> GetNotesAsync(string userId);

    /// <summary>Absences de l'étudiant (lecture seule).</summary>
    Task<List<AbsenceEtudiantViewModel>> GetAbsencesAsync(string userId);
}
