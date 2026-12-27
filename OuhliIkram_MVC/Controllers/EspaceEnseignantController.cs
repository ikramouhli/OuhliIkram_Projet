using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OuhliIkram_MVC.Entity;
using OuhliIkram_MVC.Services;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Controllers;

/// <summary>
/// Espace Enseignant : saisie et modification des notes et des absences.
/// L'enseignant ne voit que ses classes et matières (via ses affectations).
/// Chaque action revérifie côté serveur l'appartenance (classe, matière, étudiant).
/// </summary>
[Authorize(Roles = "Enseignant")]
public class EspaceEnseignantController : Controller
{
    private readonly IEnseignantEspaceService _espace;
    private readonly INoteService _noteService;
    private readonly IAbsenceService _absenceService;

    public EspaceEnseignantController(
        IEnseignantEspaceService espace,
        INoteService noteService,
        IAbsenceService absenceService)
    {
        _espace = espace;
        _noteService = noteService;
        _absenceService = absenceService;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // Liste des classes + matières de l'enseignant.
    public async Task<IActionResult> Index()
    {
        return View(await _espace.GetMesAffectationsAsync(UserId));
    }

    // ---------- Notes ----------

    [HttpGet]
    public async Task<IActionResult> Notes(int affectationId)
    {
        var affectation = await _espace.ResolveOwnedAffectationAsync(UserId, affectationId);
        if (affectation is null)
        {
            return Forbid();
        }

        SetContexte(affectation);
        return View(await _noteService.GetNotesAsync(UserId, affectationId));
    }

    [HttpGet]
    public async Task<IActionResult> CreateNote(int affectationId)
    {
        var affectation = await _espace.ResolveOwnedAffectationAsync(UserId, affectationId);
        if (affectation is null)
        {
            return Forbid();
        }

        var model = new NoteFormViewModel { AffectationId = affectation.Id };
        await BuildNoteFormAsync(model, affectation);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateNote(NoteFormViewModel model)
    {
        var affectation = await _espace.ResolveOwnedAffectationAsync(UserId, model.AffectationId);
        if (affectation is null)
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            await BuildNoteFormAsync(model, affectation);
            return View(model);
        }

        var result = await _noteService.CreateAsync(UserId, model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            await BuildNoteFormAsync(model, affectation);
            return View(model);
        }

        TempData["Success"] = "Note enregistrée avec succès.";
        return RedirectToAction(nameof(Notes), new { affectationId = model.AffectationId });
    }

    [HttpGet]
    public async Task<IActionResult> EditNote(int id)
    {
        var model = await _noteService.GetFormAsync(UserId, id);
        if (model is null)
        {
            return NotFound();
        }

        var affectation = await _espace.ResolveOwnedAffectationAsync(UserId, model.AffectationId);
        if (affectation is null)
        {
            return Forbid();
        }

        await BuildNoteFormAsync(model, affectation);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditNote(NoteFormViewModel model)
    {
        var affectation = await _espace.ResolveOwnedAffectationAsync(UserId, model.AffectationId);
        if (affectation is null)
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            await BuildNoteFormAsync(model, affectation);
            return View(model);
        }

        var result = await _noteService.UpdateAsync(UserId, model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            await BuildNoteFormAsync(model, affectation);
            return View(model);
        }

        TempData["Success"] = "Note modifiée avec succès.";
        return RedirectToAction(nameof(Notes), new { affectationId = model.AffectationId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteNote(int id, int affectationId)
    {
        var result = await _noteService.DeleteAsync(UserId, id);

        if (result.Succeeded)
        {
            TempData["Success"] = "Note supprimée avec succès.";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage;
        }

        return RedirectToAction(nameof(Notes), new { affectationId });
    }

    // ---------- Absences ----------

    [HttpGet]
    public async Task<IActionResult> Absences(int affectationId)
    {
        var affectation = await _espace.ResolveOwnedAffectationAsync(UserId, affectationId);
        if (affectation is null)
        {
            return Forbid();
        }

        SetContexte(affectation);
        return View(await _absenceService.GetAbsencesAsync(UserId, affectationId));
    }

    [HttpGet]
    public async Task<IActionResult> CreateAbsence(int affectationId)
    {
        var affectation = await _espace.ResolveOwnedAffectationAsync(UserId, affectationId);
        if (affectation is null)
        {
            return Forbid();
        }

        var model = new AbsenceFormViewModel { AffectationId = affectation.Id, Date = DateTime.Today };
        await BuildAbsenceFormAsync(model, affectation);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateAbsence(AbsenceFormViewModel model)
    {
        var affectation = await _espace.ResolveOwnedAffectationAsync(UserId, model.AffectationId);
        if (affectation is null)
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            await BuildAbsenceFormAsync(model, affectation);
            return View(model);
        }

        var result = await _absenceService.CreateAsync(UserId, model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            await BuildAbsenceFormAsync(model, affectation);
            return View(model);
        }

        TempData["Success"] = "Absence enregistrée avec succès.";
        return RedirectToAction(nameof(Absences), new { affectationId = model.AffectationId });
    }

    [HttpGet]
    public async Task<IActionResult> EditAbsence(int id)
    {
        var model = await _absenceService.GetFormAsync(UserId, id);
        if (model is null)
        {
            return NotFound();
        }

        var affectation = await _espace.ResolveOwnedAffectationAsync(UserId, model.AffectationId);
        if (affectation is null)
        {
            return Forbid();
        }

        await BuildAbsenceFormAsync(model, affectation);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditAbsence(AbsenceFormViewModel model)
    {
        var affectation = await _espace.ResolveOwnedAffectationAsync(UserId, model.AffectationId);
        if (affectation is null)
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            await BuildAbsenceFormAsync(model, affectation);
            return View(model);
        }

        var result = await _absenceService.UpdateAsync(UserId, model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            await BuildAbsenceFormAsync(model, affectation);
            return View(model);
        }

        TempData["Success"] = "Absence modifiée avec succès.";
        return RedirectToAction(nameof(Absences), new { affectationId = model.AffectationId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteAbsence(int id, int affectationId)
    {
        var result = await _absenceService.DeleteAsync(UserId, id);

        if (result.Succeeded)
        {
            TempData["Success"] = "Absence supprimée avec succès.";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage;
        }

        return RedirectToAction(nameof(Absences), new { affectationId });
    }

    // ---------- Helpers ----------

    private void SetContexte(Affectation affectation)
    {
        ViewData["AffectationId"] = affectation.Id;
        ViewData["NomClasse"] = affectation.Classe.Nom;
        ViewData["NomMatiere"] = affectation.Matiere.Nom;
    }

    private async Task BuildNoteFormAsync(NoteFormViewModel model, Affectation affectation)
    {
        model.Etudiants = await _espace.GetEtudiantsSelectAsync(affectation.ClasseId);
        SetContexte(affectation);
    }

    private async Task BuildAbsenceFormAsync(AbsenceFormViewModel model, Affectation affectation)
    {
        model.Etudiants = await _espace.GetEtudiantsSelectAsync(affectation.ClasseId);
        SetContexte(affectation);
    }
}
