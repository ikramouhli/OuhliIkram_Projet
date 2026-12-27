using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OuhliIkram_MVC.Services;
using OuhliIkram_MVC.ViewModels;

namespace OuhliIkram_MVC.Controllers;

/// <summary>
/// Gestion des classes (réservée au rôle Admin).
/// </summary>
[Authorize(Roles = "Admin")]
public class ClassesController : Controller
{
    private readonly IClasseService _classeService;

    public ClassesController(IClasseService classeService)
    {
        _classeService = classeService;
    }

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var result = await _classeService.GetAllAsync(search, page, 10);
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new ClasseFormViewModel
        {
            Filieres = await _classeService.GetFilieresSelectAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ClasseFormViewModel model)
    {
        if (model.FiliereId > 0 && !await _classeService.FiliereExistsAsync(model.FiliereId))
        {
            ModelState.AddModelError(nameof(model.FiliereId), "La filière sélectionnée n'existe pas.");
        }

        if (!ModelState.IsValid)
        {
            model.Filieres = await _classeService.GetFilieresSelectAsync();
            return View(model);
        }

        var result = await _classeService.CreateAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            model.Filieres = await _classeService.GetFilieresSelectAsync();
            return View(model);
        }

        TempData["Success"] = "Classe créée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _classeService.GetFormAsync(id);
        if (model is null)
        {
            return NotFound();
        }

        model.Filieres = await _classeService.GetFilieresSelectAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ClasseFormViewModel model)
    {
        if (model.FiliereId > 0 && !await _classeService.FiliereExistsAsync(model.FiliereId))
        {
            ModelState.AddModelError(nameof(model.FiliereId), "La filière sélectionnée n'existe pas.");
        }

        if (!ModelState.IsValid)
        {
            model.Filieres = await _classeService.GetFilieresSelectAsync();
            return View(model);
        }

        var result = await _classeService.UpdateAsync(model);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            model.Filieres = await _classeService.GetFilieresSelectAsync();
            return View(model);
        }

        TempData["Success"] = "Classe modifiée avec succès.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var model = await _classeService.GetListItemAsync(id);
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
        var result = await _classeService.DeleteAsync(id);

        if (result.Succeeded)
        {
            TempData["Success"] = "Classe supprimée avec succès.";
        }
        else
        {
            TempData["Error"] = result.ErrorMessage;
        }

        return RedirectToAction(nameof(Index));
    }
}
