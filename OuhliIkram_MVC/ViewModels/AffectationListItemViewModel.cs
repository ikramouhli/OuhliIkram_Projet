namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Affectation affichée dans la liste.
/// </summary>
public class AffectationListItemViewModel
{
    public int Id { get; set; }

    public string NomClasse { get; set; } = null!;

    public string NomMatiere { get; set; } = null!;

    public string NomEnseignant { get; set; } = null!;
}
