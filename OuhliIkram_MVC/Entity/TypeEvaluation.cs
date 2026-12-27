using System.ComponentModel.DataAnnotations;

namespace OuhliIkram_MVC.Entity;

/// <summary>
/// Type d'évaluation d'une note.
/// </summary>
public enum TypeEvaluation
{
    [Display(Name = "Contrôle")]
    Controle = 0,

    [Display(Name = "Examen")]
    Examen = 1,

    [Display(Name = "Travaux pratiques")]
    TP = 2,

    [Display(Name = "Oral")]
    Oral = 3
}
