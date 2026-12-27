using System.ComponentModel.DataAnnotations;

namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Modèle du formulaire de connexion.
/// </summary>
public class LoginViewModel
{
    [Required(ErrorMessage = "L'email est obligatoire.")]
    [EmailAddress(ErrorMessage = "L'email n'est pas valide.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
    [DataType(DataType.Password)]
    [Display(Name = "Mot de passe")]
    public string Password { get; set; } = null!;

    [Display(Name = "Se souvenir de moi")]
    public bool RememberMe { get; set; }
}
