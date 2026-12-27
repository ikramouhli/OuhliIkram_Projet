namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Matière affichée dans la liste (avec les compteurs liés).
/// </summary>
public class MatiereListItemViewModel
{
    public int Id { get; set; }

    public string Nom { get; set; } = null!;

    public string Code { get; set; } = null!;

    public int Coefficient { get; set; }

    public int NombreAffectations { get; set; }

    public int NombreNotes { get; set; }

    public int NombreAbsences { get; set; }
}
