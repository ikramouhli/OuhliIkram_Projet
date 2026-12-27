namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Enseignant affiché dans la liste.
/// </summary>
public class EnseignantListItemViewModel
{
    public int Id { get; set; }

    public string Nom { get; set; } = null!;

    public string Prenom { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Specialite { get; set; }

    public int NombreAffectations { get; set; }

    public bool ACompte { get; set; }
}
