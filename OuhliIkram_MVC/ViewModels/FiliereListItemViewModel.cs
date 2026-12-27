namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Filière affichée dans la liste (avec le nombre de classes liées).
/// </summary>
public class FiliereListItemViewModel
{
    public int Id { get; set; }

    public string Nom { get; set; } = null!;

    public string Code { get; set; } = null!;

    public string? Description { get; set; }

    public int NombreClasses { get; set; }
}
