namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Affectation (classe + matière) vue par l'enseignant connecté.
/// </summary>
public class AffectationEnseignantListItemViewModel
{
    public int AffectationId { get; set; }

    public string NomClasse { get; set; } = null!;

    public string NomMatiere { get; set; } = null!;

    public int NombreEtudiants { get; set; }
}
