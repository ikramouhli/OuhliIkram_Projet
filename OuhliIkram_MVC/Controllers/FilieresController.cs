using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OuhliIkram_MVC.Services;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Controllers;

/// <summary>
/// Gestion des filières (réservée au rôle Admin).
/// </summary>
[Authorize(Roles = "Admin")]
public class FilieresController : Controller
{
    private readonly IFiliereService _filiereService;

    public FilieresController(IFiliereService filiereService)
    {
        _filiereService = filiereService;
    }

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var result = await _filiereService.GetAllAsync(search, page, 10);
        return View(result);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new FiliereFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FiliereFormViewModel model)
    {
        if (await _filiereService.CodeExistsAsync(model.Code))
        {
            ModelState.AddModelError(nameof(model.Code), "Ce code est déjà utilisé par une autre filière.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _filiereService.CreateAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(model);
        }

        TempData["Success"] = "Filière créée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _filiereService.GetFormAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(FiliereFormViewModel model)
    {
        if (await _filiereService.CodeExistsAsync(model.Code, model.Id))
        {
            ModelState.AddModelError(nameof(model.Code), "Ce code est déjà utilisé par une autre filière.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _filiereService.UpdateAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(model);
        }

        TempData["Success"] = "Filière modifiée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _filiereService.GetListItemAsync(id);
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
        var result = await _filiereService.DeleteAsync(id);

        if (result.Succeeded)
        {
            TempData["Success"] = "Filière supprimée avec succès.";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage;
        }

        return RedirectToAction(nameof(Index));
    }
}
