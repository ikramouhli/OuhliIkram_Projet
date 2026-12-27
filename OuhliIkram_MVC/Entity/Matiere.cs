using System.ComponentModel.DataAnnotations;

namespace OuhliIkram_MVC.Entity;

/// <summary>
/// Matière enseignée.
/// Relations 1-N : plusieurs affectations, notes et absences.
/// </summary>
public class Matiere
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom de la matière est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Nom")]
    public string Nom { get; set; } = null!;

    [Required(ErrorMessage = "Le code de la matière est obligatoire.")]
    [StringLength(20)]
    [Display(Name = "Code")]
    public string Code { get; set; } = null!;

    [Range(1, 100, ErrorMessage = "Le coefficient doit être supérieur à 0.")]
    [Display(Name = "Coefficient")]
    public int Coefficient { get; set; }

    // Navigation
    public ICollection<Affectation> Affectations { get; set; } = new List<Affectation>();
    public ICollection<Note> Notes { get; set; } = new List<Note>();
    public ICollection<Absence> Absences { get; set; } = new List<Absence>();
}
