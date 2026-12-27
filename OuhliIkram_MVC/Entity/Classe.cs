using System.ComponentModel.DataAnnotations;

namespace OuhliIkram_MVC.Entity;

/// <summary>
/// Classe (groupe d'étudiants) rattachée à une filière.
/// Relation 1-N : une classe contient plusieurs étudiants.
/// </summary>
public class Classe
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom de la classe est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Nom")]
    public string Nom { get; set; } = null!;

    [Required(ErrorMessage = "Le niveau est obligatoire.")]
    [StringLength(50)]
    [Display(Name = "Niveau")]
    public string Niveau { get; set; } = null!;

    // Clé étrangère vers Filiere
    [Display(Name = "Filière")]
    public int FiliereId { get; set; }
    public Filiere Filiere { get; set; } = null!;

    // Navigation
    public ICollection<Etudiant> Etudiants { get; set; } = new List<Etudiant>();
    public ICollection<Affectation> Affectations { get; set; } = new List<Affectation>();
}
