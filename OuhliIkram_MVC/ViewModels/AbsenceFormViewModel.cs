using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using OuhliIkram_MVC.Models;

namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Formulaire de saisie / modification d'une absence (espace Enseignant).
/// </summary>
public class AbsenceFormViewModel
{
    public int Id { get; set; }

    // Affectation de l'enseignant (classe + matière) servant de contexte.
    public int AffectationId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Veuillez sélectionner un étudiant.")]
    [Display(Name = "Étudiant")]
    public int EtudiantId { get; set; }

    [Required(ErrorMessage = "La date est obligatoire.")]
    [DataType(DataType.Date)]
    [NotInFuture(ErrorMessage = "La date ne peut pas être dans le futur.")]
    [Display(Name = "Date")]
    public DateTime? Date { get; set; }

    [Display(Name = "Justifiée")]
    public bool Justifiee { get; set; }

    [StringLength(500)]
    [Display(Name = "Motif")]
    public string? Motif { get; set; }

    public IEnumerable<SelectListItem> Etudiants { get; set; } = new List<SelectListItem>();
}
