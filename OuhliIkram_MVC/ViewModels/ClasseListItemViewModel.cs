namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Classe affichée dans la liste (avec la filière et les compteurs liés).
/// </summary>
public class ClasseListItemViewModel
{
    public int Id { get; set; }

    public string Nom { get; set; } = null!;

    public string Niveau { get; set; } = null!;

    public string NomFiliere { get; set; } = null!;

    public int NombreEtudiants { get; set; }

    public int NombreAffectations { get; set; }
}
