namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Bulletin de l'étudiant : moyennes par matière et moyenne générale pondérée.
/// </summary>
public class BulletinViewModel
{
    public string NomComplet { get; set; } = null!;

    public string Matricule { get; set; } = null!;

    public string NomClasse { get; set; } = null!;

    public List<MoyenneMatiereViewModel> MoyennesParMatiere { get; set; } = new();

    // Null si l'étudiant n'a aucune note.
    public decimal? MoyenneGenerale { get; set; }

    public int NombreAbsences { get; set; }

    public int NombreAbsencesNonJustifiees { get; set; }
}
