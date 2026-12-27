namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Absence vue par l'étudiant connecté (lecture seule).
/// </summary>
public class AbsenceEtudiantViewModel
{
    public string NomMatiere { get; set; } = null!;

    public DateTime Date { get; set; }

    public bool Justifiee { get; set; }

    public string? Motif { get; set; }
}
