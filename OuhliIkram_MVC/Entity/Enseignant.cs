using System.ComponentModel.DataAnnotations;

namespace OuhliIkram_MVC.Entity;

/// <summary>
/// Enseignant.
/// Relation 1-N : un enseignant a plusieurs affectations (classe + matière).
/// </summary>
public class Enseignant
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Nom")]
    public string Nom { get; set; } = null!;

    [Required(ErrorMessage = "Le prénom est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Prénom")]
    public string Prenom { get; set; } = null!;

    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "L'email n'est pas valide.")]
    [StringLength(150)]
    [Display(Name = "Email")]
    public string Email { get; set; } = null!;

    [StringLength(100)]
    [Display(Name = "Spécialité")]
    public string? Specialite { get; set; }

    // Lien vers le compte Identity (nullable : compte créé par l'Admin).
    [StringLength(450)]
    [Display(Name = "Compte utilisateur")]
    public string? IdentityUserId { get; set; }

    // Navigation
    public ICollection<Affectation> Affectations { get; set; } = new List<Affectation>();
}
