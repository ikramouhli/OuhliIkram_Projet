using System.ComponentModel.DataAnnotations;

namespace OuhliIkram_MVC.Entity;

/// <summary>
/// Note obtenue par un étudiant dans une matière.
/// Table de liaison N-N entre Etudiant et Matiere.
/// La valeur est comprise entre 0 et 20 (annotation + contrainte CHECK en base).
/// </summary>
public class Note
{
    public int Id { get; set; }

    [Range(0, 20, ErrorMessage = "La note doit être comprise entre 0 et 20.")]
    [Display(Name = "Valeur")]
    public decimal Valeur { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date d'évaluation")]
    public DateTime DateEvaluation { get; set; }

    [Display(Name = "Type d'évaluation")]
    public TypeEvaluation TypeEvaluation { get; set; }

    // Clé étrangère vers Etudiant
    [Display(Name = "Étudiant")]
    public int EtudiantId { get; set; }
    public Etudiant Etudiant { get; set; } = null!;

    // Clé étrangère vers Matiere
    [Display(Name = "Matière")]
    public int MatiereId { get; set; }
    public Matiere Matiere { get; set; } = null!;
}
