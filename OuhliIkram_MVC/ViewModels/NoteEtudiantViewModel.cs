using OuhliIkram_MVC.Entity;

namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Note vue par l'étudiant connecté (lecture seule).
/// </summary>
public class NoteEtudiantViewModel
{
    public string NomMatiere { get; set; } = null!;

    public int Coefficient { get; set; }

    public decimal Valeur { get; set; }

    public DateTime DateEvaluation { get; set; }

    public TypeEvaluation TypeEvaluation { get; set; }
}
