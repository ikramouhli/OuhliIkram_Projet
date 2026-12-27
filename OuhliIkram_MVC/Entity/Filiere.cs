using System.ComponentModel.DataAnnotations;

namespace OuhliIkram_MVC.Entity;

/// <summary>
/// Filière d'études (ex : Développement Digital).
/// Relation 1-N : une filière contient plusieurs classes.
/// </summary>
public class Filiere
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom de la filière est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Nom")]
    public string Nom { get; set; } = null!;

    [Required(ErrorMessage = "Le code de la filière est obligatoire.")]
    [StringLength(20)]
    [Display(Name = "Code")]
    public string Code { get; set; } = null!;

    [StringLength(500)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    // Navigation
    public ICollection<Classe> Classes { get; set; } = new List<Classe>();
}
