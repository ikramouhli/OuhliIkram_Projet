using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OuhliIkram_MVC.Services;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Controllers;

/// <summary>
/// Gestion des matières (réservée au rôle Admin).
/// </summary>
[Authorize(Roles = "Admin")]
public class MatieresController : Controller
{
    private readonly IMatiereService _matiereService;

    public MatieresController(IMatiereService matiereService)
    {
        _matiereService = matiereService;
    }

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var result = await _matiereService.GetAllAsync(search, page, 10);
        return View(result);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new MatiereFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MatiereFormViewModel model)
    {
        if (await _matiereService.CodeExistsAsync(model.Code))
        {
            ModelState.AddModelError(nameof(model.Code), "Ce code est déjà utilisé par une autre matière.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _matiereService.CreateAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(model);
        }

        TempData["Success"] = "Matière créée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _matiereService.GetFormAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(MatiereFormViewModel model)
    {
        if (await _matiereService.CodeExistsAsync(model.Code, model.Id))
        {
            ModelState.AddModelError(nameof(model.Code), "Ce code est déjà utilisé par une autre matière.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _matiereService.UpdateAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(model);
        }

        TempData["Success"] = "Matière modifiée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _matiereService.GetListItemAsync(id);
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
        var result = await _matiereService.DeleteAsync(id);

        if (result.Succeeded)
        {
            TempData["Success"] = "Matière supprimée avec succès.";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage;
        }

        return RedirectToAction(nameof(Index));
    }
}
