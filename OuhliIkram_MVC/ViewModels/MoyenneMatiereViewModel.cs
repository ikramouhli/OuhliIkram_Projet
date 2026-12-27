namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Moyenne d'une matière pour un étudiant.
/// </summary>
public class MoyenneMatiereViewModel
{
    public string NomMatiere { get; set; } = null!;

    public int Coefficient { get; set; }

    public int NombreNotes { get; set; }

    // Null lorsqu'aucune note n'existe pour la matière.
    public decimal? Moyenne { get; set; }
}
