using System.ComponentModel.DataAnnotations;

namespace Discord.Models.DTOs;

/// <summary>
/// DTO for registering a new user.
/// </summary>
public class RegisterDto
{
    /// <summary>
    /// Username (minimum 3 characters)
    /// </summary>
    /// <example>john_doe</example>
    [Required(ErrorMessage = "Le nom d'utilisateur est requis")]
    [MinLength(3, ErrorMessage = "Le nom d'utilisateur doit contenir au moins 3 caractères")]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Valid email address
    /// </summary>
    /// <example>john@example.com</example>
    [Required(ErrorMessage = "L'email est requis")]
    [EmailAddress(ErrorMessage = "L'email n'est pas valide")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Password (minimum 6 characters)
    /// </summary>
    /// <example>password123</example>
    [Required(ErrorMessage = "Le mot de passe est requis")]
    [MinLength(6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères")]
    public string Password { get; set; } = string.Empty;
}

