using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OuhliIkram_MVC.Services;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Controllers;

/// <summary>
/// Gestion des affectations classe + matière + enseignant (réservée au rôle Admin).
/// </summary>
[Authorize(Roles = "Admin")]
public class AffectationsController : Controller
{
    private readonly IAffectationService _affectationService;

    public AffectationsController(IAffectationService affectationService)
    {
        _affectationService = affectationService;
    }

    public async Task<IActionResult> Index()
    {
        var affectations = await _affectationService.GetAllAsync();
        return View(affectations);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        return View(await BuildFormAsync(new AffectationFormViewModel()));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AffectationFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        var result = await _affectationService.CreateAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(await BuildFormAsync(model));
        }

        TempData["Success"] = "Affectation créée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _affectationService.GetFormAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View(await BuildFormAsync(model));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AffectationFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(await BuildFormAsync(model));
        }

        var result = await _affectationService.UpdateAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(await BuildFormAsync(model));
        }

        TempData["Success"] = "Affectation modifiée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _affectationService.GetAllAsync();
        var affectation = model.FirstOrDefault(a => a.Id == id);
        if (affectation is null)
        {
            return NotFound();
        }

        return View(affectation);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _affectationService.DeleteAsync(id);

        if (result.Succeeded)
        {
            TempData["Success"] = "Affectation supprimée avec succès.";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<AffectationFormViewModel> BuildFormAsync(AffectationFormViewModel model)
    {
        model.Classes = await _affectationService.GetClassesSelectAsync();
        model.Matieres = await _affectationService.GetMatieresSelectAsync();
        model.Enseignants = await _affectationService.GetEnseignantsSelectAsync();
        return model;
    }
}
