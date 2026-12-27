using System.ComponentModel.DataAnnotations;

namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Formulaire de création / modification d'une matière.
/// </summary>
public class MatiereFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Nom")]
    public string Nom { get; set; } = null!;

    [Required(ErrorMessage = "Le code est obligatoire.")]
    [StringLength(20)]
    [Display(Name = "Code")]
    public string Code { get; set; } = null!;

    [Range(1, 100, ErrorMessage = "Le coefficient doit être supérieur à 0.")]
    [Display(Name = "Coefficient")]
    public int Coefficient { get; set; }
}
