namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Statistiques affichées dans les cartes du tableau de bord Administrateur.
/// </summary>
public class DashboardAdminViewModel
{
    public int NombreFilieres { get; set; }

    public int NombreClasses { get; set; }

    public int NombreMatieres { get; set; }

    public int NombreEtudiants { get; set; }

    public int NombreEnseignants { get; set; }

    public int NombreAffectations { get; set; }

    public int NombreNotes { get; set; }

    public int NombreAbsences { get; set; }
}
