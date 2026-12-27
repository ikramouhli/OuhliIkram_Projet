using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Formulaire de création / modification d'une affectation
/// (classe + matière + enseignant).
/// </summary>
public class AffectationFormViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Veuillez sélectionner une classe.")]
    [Display(Name = "Classe")]
    public int ClasseId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Veuillez sélectionner une matière.")]
    [Display(Name = "Matière")]
    public int MatiereId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Veuillez sélectionner un enseignant.")]
    [Display(Name = "Enseignant")]
    public int EnseignantId { get; set; }

    public IEnumerable<SelectListItem> Classes { get; set; } = new List<SelectListItem>();

    public IEnumerable<SelectListItem> Matieres { get; set; } = new List<SelectListItem>();

    public IEnumerable<SelectListItem> Enseignants { get; set; } = new List<SelectListItem>();
}
