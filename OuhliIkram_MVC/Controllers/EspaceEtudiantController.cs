using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OuhliIkram_MVC.Services;

namespace OuhliIkram_MVC.Controllers;

/// <summary>
/// Espace Étudiant en lecture seule : notes, absences et bulletin.
/// L'étudiant est identifié par le compte connecté (aucun identifiant dans l'URL).
/// </summary>
[Authorize(Roles = "Etudiant")]
public class EspaceEtudiantController : Controller
{
    private readonly IEtudiantEspaceService _espace;

    public EspaceEtudiantController(IEtudiantEspaceService espace)
    {
        _espace = espace;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Bulletin : moyennes par matière et moyenne générale pondérée.
    public async Task<IActionResult> Index()
    {
        var bulletin = await _espace.GetBulletinAsync(UserId);
        if (bulletin is null)
        {
            return View("CompteNonLie");
        }

        return View(bulletin);
    }

    public async Task<IActionResult> Notes()
    {
        return View(await _espace.GetNotesAsync(UserId));
    }

    public async Task<IActionResult> Absences()
    {
        return View(await _espace.GetAbsencesAsync(UserId));
    }
}
