using System.ComponentModel.DataAnnotations;

namespace Discord.Models.DTOs;

/// <summary>
/// DTO pour le rafraîchissement d'un token
/// </summary>
public class RefreshTokenDto
{
    /// <summary>
    /// Token de rafraîchissement obtenu lors de la connexion ou de l'enregistrement
    /// </summary>
    /// <example>base64encodedrefreshtoken...</example>
    [Required(ErrorMessage = "Le refresh token est requis")]
    public string RefreshToken { get; set; } = string.Empty;
}

