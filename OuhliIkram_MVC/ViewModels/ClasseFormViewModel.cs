using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Formulaire de création / modification d'une classe.
/// </summary>
public class ClasseFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Nom")]
    public string Nom { get; set; } = null!;

    [Required(ErrorMessage = "Le niveau est obligatoire.")]
    [StringLength(50)]
    [Display(Name = "Niveau")]
    public string Niveau { get; set; } = null!;

    [Required(ErrorMessage = "La filière est obligatoire.")]
    [Range(1, int.MaxValue, ErrorMessage = "Veuillez sélectionner une filière.")]
    [Display(Name = "Filière")]
    public int FiliereId { get; set; }

    public IEnumerable<SelectListItem> Filieres { get; set; } = new List<SelectListItem>();
}
