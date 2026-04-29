using System.ComponentModel.DataAnnotations;

namespace Discord.Models.DTOs;

/// <summary>
/// DTO pour l'enregistrement d'un nouvel utilisateur
/// </summary>
public class RegisterDto
{
    /// <summary>
    /// Nom d'utilisateur (minimum 3 caractères)
    /// </summary>
    /// <example>john_doe</example>
    [Required(ErrorMessage = "Le nom d'utilisateur est requis")]
    [MinLength(3, ErrorMessage = "Le nom d'utilisateur doit contenir au moins 3 caractères")]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Adresse email valide
    /// </summary>
    /// <example>john@example.com</example>
    [Required(ErrorMessage = "L'email est requis")]
    [EmailAddress(ErrorMessage = "L'email n'est pas valide")]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Mot de passe (minimum 6 caractères)
    /// </summary>
    /// <example>password123</example>
    [Required(ErrorMessage = "Le mot de passe est requis")]
    [MinLength(6, ErrorMessage = "Le mot de passe doit contenir au moins 6 caractères")]
    public string Password { get; set; } = string.Empty;
}

