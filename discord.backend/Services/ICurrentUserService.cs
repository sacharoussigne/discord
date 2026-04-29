namespace Discord.Services;

/// <summary>
/// Fournit des informations sur l'utilisateur actuellement authentifié.
/// Couche d'infrastructure pour éviter que les contrôleurs manipulent directement HttpContext/claims.
/// </summary>
public interface ICurrentUserService
{
    /// <summary>
    /// Identifiant de l'utilisateur courant ou null si non authentifié.
    /// </summary>
    int? UserId { get; }
}

