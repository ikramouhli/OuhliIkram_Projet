using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OuhliIkram_MVC.Services;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Controllers;

/// <summary>
/// Gestion des étudiants (réservée au rôle Admin).
/// La création crée aussi le compte Identity avec le rôle Etudiant.
/// </summary>
[Authorize(Roles = "Admin")]
public class EtudiantsController : Controller
{
    private readonly IEtudiantService _etudiantService;

    public EtudiantsController(IEtudiantService etudiantService)
    {
        _etudiantService = etudiantService;
    }

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var result = await _etudiantService.GetAllAsync(search, page, 10);
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new EtudiantFormViewModel
        {
            Classes = await _etudiantService.GetClassesSelectAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EtudiantFormViewModel model)
    {
        if (await _etudiantService.MatriculeExistsAsync(model.Matricule))
        {
            ModelState.AddModelError(nameof(model.Matricule), "Ce matricule est déjà utilisé.");
        }

        if (await _etudiantService.EmailTakenAsync(model.Email))
        {
            ModelState.AddModelError(nameof(model.Email), "Un compte existe déjà avec cet email.");
        }

        if (string.IsNullOrWhiteSpace(model.MotDePasse))
        {
            ModelState.AddModelError(nameof(model.MotDePasse), "Le mot de passe temporaire est obligatoire.");
        }

        if (!ModelState.IsValid)
        {
            model.Classes = await _etudiantService.GetClassesSelectAsync();
            return View(model);
        }

        var result = await _etudiantService.CreateAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            model.Classes = await _etudiantService.GetClassesSelectAsync();
            return View(model);
        }

        TempData["Success"] = "Étudiant créé avec succès (compte utilisateur inclus).";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _etudiantService.GetFormAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        model.Classes = await _etudiantService.GetClassesSelectAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EtudiantFormViewModel model)
    {
        if (await _etudiantService.MatriculeExistsAsync(model.Matricule, model.Id))
        {
            ModelState.AddModelError(nameof(model.Matricule), "Ce matricule est déjà utilisé.");
        }

        if (await _etudiantService.EmailTakenAsync(model.Email, model.Id))
        {
            ModelState.AddModelError(nameof(model.Email), "Un compte existe déjà avec cet email.");
        }

        if (!ModelState.IsValid)
        {
            model.Classes = await _etudiantService.GetClassesSelectAsync();
            return View(model);
        }

        var result = await _etudiantService.UpdateAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            model.Classes = await _etudiantService.GetClassesSelectAsync();
            return View(model);
        }

        TempData["Success"] = "Étudiant modifié avec succès.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _etudiantService.GetListItemAsync(id);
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
        var result = await _etudiantService.DeleteAsync(id);

        if (result.Succeeded)
        {
            TempData["Success"] = "Étudiant supprimé avec succès (compte utilisateur inclus).";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage;
        }

        return RedirectToAction(nameof(Index));
    }
}
