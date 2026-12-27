using System.ComponentModel.DataAnnotations;

namespace OuhliIkram_MVC.Entity;

/// <summary>
/// Étudiant inscrit dans une classe.
/// Relations 1-N : un étudiant a plusieurs notes et plusieurs absences.
/// </summary>
public class Etudiant
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le matricule est obligatoire.")]
    [StringLength(30)]
    [Display(Name = "Matricule")]
    public string Matricule { get; set; } = null!;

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

    [DataType(DataType.Date)]
    [Display(Name = "Date de naissance")]
    public DateTime DateNaissance { get; set; }

    // Clé étrangère vers Classe
    [Display(Name = "Classe")]
    public int ClasseId { get; set; }
    public Classe Classe { get; set; } = null!;

    // Lien vers le compte Identity (nullable : compte créé par l'Admin).
    [StringLength(450)]
    [Display(Name = "Compte utilisateur")]
    public string? IdentityUserId { get; set; }

    // Navigation
    public ICollection<Note> Notes { get; set; } = new List<Note>();
    public ICollection<Absence> Absences { get; set; } = new List<Absence>();
}
