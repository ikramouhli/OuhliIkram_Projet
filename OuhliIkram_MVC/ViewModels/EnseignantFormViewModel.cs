using System.ComponentModel.DataAnnotations;

namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Formulaire de création / modification d'un enseignant.
/// Le mot de passe temporaire n'est utilisé qu'à la création (compte Identity).
/// </summary>
public class EnseignantFormViewModel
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

    [StringLength(100, MinimumLength = 8, ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe temporaire")]
    public string? MotDePasse { get; set; }

    [DataType(DataType.Password)]
    [Compare(nameof(MotDePasse), ErrorMessage = "Les mots de passe ne correspondent pas.")]
    [Display(Name = "Confirmer le mot de passe")]
    public string? ConfirmationMotDePasse { get; set; }
}
