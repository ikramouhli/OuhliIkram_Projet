using System.ComponentModel.DataAnnotations;

namespace OuhliIkram_MVC.Models;

/// <summary>
/// Vérifie qu'une date (au format jour) n'est pas dans le futur.
/// Utilisé pour les dates d'évaluation et d'absence.
/// </summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class NotInFutureAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        // Les valeurs nulles sont gérées par l'attribut [Required].
        if (value is not DateTime date)
        {
            return true;
        }

        return date.Date <= DateTime.Today;
    }
}
