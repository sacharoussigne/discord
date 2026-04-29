namespace Discord.Models.DTOs;

/// <summary>
/// DTO de réponse contenant les tokens d'authentification
/// </summary>
public class TokenResponseDto
{
    /// <summary>
    /// Token JWT d'accès (à utiliser dans l'en-tête Authorization: Bearer {token})
    /// </summary>
    /// <example>eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...</example>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// Token de rafraîchissement (utilisé pour obtenir un nouveau token d'accès)
    /// </summary>
    /// <example>base64encodedrefreshtoken...</example>
    public string RefreshToken { get; set; } = string.Empty;

    /// <summary>
    /// Date et heure d'expiration du token d'accès
    /// </summary>
    /// <example>2024-01-01T12:00:00Z</example>
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// Type de token (toujours "Bearer")
    /// </summary>
    /// <example>Bearer</example>
    public string TokenType { get; set; } = "Bearer";

    /// <summary>
    /// Informations publiques sur l'utilisateur connecté (sans mot de passe)
    /// </summary>
    public UserDto? User { get; set; }
}

