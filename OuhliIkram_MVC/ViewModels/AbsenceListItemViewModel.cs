namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Absence affichée dans la liste de l'espace Enseignant.
/// </summary>
public class AbsenceListItemViewModel
{
    public int Id { get; set; }

    public string Matricule { get; set; } = null!;

    public string NomEtudiant { get; set; } = null!;

    public DateTime Date { get; set; }

    public bool Justifiee { get; set; }

    public string? Motif { get; set; }
}
