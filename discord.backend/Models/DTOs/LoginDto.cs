using System.ComponentModel.DataAnnotations;

namespace Discord.Models.DTOs;

/// <summary>
/// DTO for user login.
/// </summary>
public class LoginDto
{
    /// <summary>
    /// Email or username
    /// </summary>
    /// <example>john@example.com</example>
    [Required(ErrorMessage = "L'email ou le nom d'utilisateur est requis")]
    public string EmailOrUsername { get; set; } = string.Empty;

    /// <summary>
    /// User password
    /// </summary>
    /// <example>password123</example>
    [Required(ErrorMessage = "Le mot de passe est requis")]
    public string Password { get; set; } = string.Empty;
}

