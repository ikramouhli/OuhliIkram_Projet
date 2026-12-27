using System.ComponentModel.DataAnnotations;

namespace OuhliIkram_MVC.Entity;

/// <summary>
/// Affectation : relie une classe, une matière et un enseignant.
/// Table de liaison N-N entre Classe et Matiere, portant aussi l'Enseignant.
/// Contrainte d'unicité sur (ClasseId, MatiereId) : un seul enseignant par matière et par classe.
/// </summary>
public class Affectation
{
    public int Id { get; set; }

    [Display(Name = "Classe")]
    public int ClasseId { get; set; }
    public Classe Classe { get; set; } = null!;

    [Display(Name = "Matière")]
    public int MatiereId { get; set; }
    public Matiere Matiere { get; set; } = null!;

    [Display(Name = "Enseignant")]
    public int EnseignantId { get; set; }
    public Enseignant Enseignant { get; set; } = null!;
}
