namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Informations de pagination pour la vue partielle _Pagination.
/// </summary>
public class PaginationViewModel
{
    public int Page { get; init; }
    public int TotalPages { get; init; }
    public string? Search { get; init; }
}
