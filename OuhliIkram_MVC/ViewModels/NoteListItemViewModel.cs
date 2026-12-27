using OuhliIkram_MVC.Entity;

namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Note affichée dans la liste de l'espace Enseignant.
/// </summary>
public class NoteListItemViewModel
{
    public int Id { get; set; }

    public string Matricule { get; set; } = null!;

    public string NomEtudiant { get; set; } = null!;

    public decimal Valeur { get; set; }

    public DateTime DateEvaluation { get; set; }

    public TypeEvaluation TypeEvaluation { get; set; }
}
