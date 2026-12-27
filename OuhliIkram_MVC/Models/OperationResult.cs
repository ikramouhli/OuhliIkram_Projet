namespace OuhliIkram_MVC.Models;

/// <summary>
/// Résultat d'une opération métier (création, modification, suppression).
/// Permet de remonter un message d'erreur clair au contrôleur.
/// </summary>
public class OperationResult
{
    public bool Succeeded { get; init; }

    public string? ErrorMessage { get; init; }

    public static OperationResult Success() => new() { Succeeded = true };

    public static OperationResult Failure(string message) => new() { Succeeded = false, ErrorMessage = message };
}
