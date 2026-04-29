using System.ComponentModel.DataAnnotations;

namespace Discord.Models.DTOs;

/// <summary>
/// DTO pour la connexion d'un utilisateur
/// </summary>
public class LoginDto
{
    /// <summary>
    /// Email ou nom d'utilisateur
    /// </summary>
    /// <example>john@example.com</example>
    [Required(ErrorMessage = "L'email ou le nom d'utilisateur est requis")]
    public string EmailOrUsername { get; set; } = string.Empty;

    /// <summary>
    /// Mot de passe de l'utilisateur
    /// </summary>
    /// <example>password123</example>
    [Required(ErrorMessage = "Le mot de passe est requis")]
    public string Password { get; set; } = string.Empty;
}

