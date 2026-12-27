namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Étudiant affiché dans la liste.
/// </summary>
public class EtudiantListItemViewModel
{
    public int Id { get; set; }

    public string Matricule { get; set; } = null!;

    public string Nom { get; set; } = null!;

    public string Prenom { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string NomClasse { get; set; } = null!;

    public int NombreNotes { get; set; }

    public int NombreAbsences { get; set; }

    public bool ACompte { get; set; }
}
