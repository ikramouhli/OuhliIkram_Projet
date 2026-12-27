using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using OuhliIkram_MVC.Entity;
using OuhliIkram_MVC.Models;

namespace OuhliIkram_MVC.ViewModels;

/// <summary>
/// Formulaire de saisie / modification d'une note (espace Enseignant).
/// Le contexte (classe + matière) est porté par l'affectation de l'enseignant.
/// </summary>
public class NoteFormViewModel
{
    public int Id { get; set; }

    // Affectation de l'enseignant (classe + matière) servant de contexte.
    public int AffectationId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Veuillez sélectionner un étudiant.")]
    [Display(Name = "Étudiant")]
    public int EtudiantId { get; set; }

    [Range(0, 20, ErrorMessage = "La note doit être comprise entre 0 et 20.")]
    [Display(Name = "Valeur")]
    public decimal Valeur { get; set; }

    [Required(ErrorMessage = "La date d'évaluation est obligatoire.")]
    [DataType(DataType.Date)]
    [NotInFuture(ErrorMessage = "La date d'évaluation ne peut pas être dans le futur.")]
    [Display(Name = "Date d'évaluation")]
    public DateTime? DateEvaluation { get; set; }

    [Display(Name = "Type d'évaluation")]
    public TypeEvaluation TypeEvaluation { get; set; }

    public IEnumerable<SelectListItem> Etudiants { get; set; } = new List<SelectListItem>();
}
