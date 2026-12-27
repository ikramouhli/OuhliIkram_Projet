using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OuhliIkram_MVC.Services;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Controllers;

/// <summary>
/// Gestion des enseignants (réservée au rôle Admin).
/// La création crée aussi le compte Identity avec le rôle Enseignant.
/// </summary>
[Authorize(Roles = "Admin")]
public class EnseignantsController : Controller
{
    private readonly IEnseignantService _enseignantService;

    public EnseignantsController(IEnseignantService enseignantService)
    {
        _enseignantService = enseignantService;
    }

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var result = await _enseignantService.GetAllAsync(search, page, 10);
        return View(result);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new EnseignantFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EnseignantFormViewModel model)
    {
        if (await _enseignantService.EmailTakenAsync(model.Email))
        {
            ModelState.AddModelError(nameof(model.Email), "Un compte existe déjà avec cet email.");
        }

        if (string.IsNullOrWhiteSpace(model.MotDePasse))
        {
            ModelState.AddModelError(nameof(model.MotDePasse), "Le mot de passe temporaire est obligatoire.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _enseignantService.CreateAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(model);
        }

        TempData["Success"] = "Enseignant créé avec succès (compte utilisateur inclus).";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _enseignantService.GetFormAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EnseignantFormViewModel model)
    {
        if (await _enseignantService.EmailTakenAsync(model.Email, model.Id))
        {
            ModelState.AddModelError(nameof(model.Email), "Un compte existe déjà avec cet email.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _enseignantService.UpdateAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(model);
        }

        TempData["Success"] = "Enseignant modifié avec succès.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _enseignantService.GetListItemAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _enseignantService.DeleteAsync(id);

        if (result.Succeeded)
        {
            TempData["Success"] = "Enseignant supprimé avec succès (compte utilisateur inclus).";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage;
        }

        return RedirectToAction(nameof(Index));
    }
}
