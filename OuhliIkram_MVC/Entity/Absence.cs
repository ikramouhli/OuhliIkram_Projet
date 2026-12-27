using System.ComponentModel.DataAnnotations;

namespace OuhliIkram_MVC.Entity;

/// <summary>
/// Absence d'un étudiant à une séance d'une matière.
/// Liée à Etudiant et Matiere.
/// </summary>
public class Absence
{
    public int Id { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date")]
    public DateTime Date { get; set; }

    [Display(Name = "Justifiée")]
    public bool Justifiee { get; set; }

    [StringLength(500)]
    [Display(Name = "Motif")]
    public string? Motif { get; set; }

    // Clé étrangère vers Etudiant
    [Display(Name = "Étudiant")]
    public int EtudiantId { get; set; }
    public Etudiant Etudiant { get; set; } = null!;

    // Clé étrangère vers Matiere
    [Display(Name = "Matière")]
    public int MatiereId { get; set; }
    public Matiere Matiere { get; set; } = null!;
}
