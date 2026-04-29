namespace Discord.Models.DTOs;

/// <summary>
/// Représentation publique d'un utilisateur (sans mot de passe)
/// </summary>
public class UserDto
{
    /// <summary>
    /// Identifiant unique de l'utilisateur
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Nom d'utilisateur
    /// </summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Adresse email de l'utilisateur
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Date de création du compte
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
