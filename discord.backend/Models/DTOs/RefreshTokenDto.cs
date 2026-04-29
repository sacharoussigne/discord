using System.ComponentModel.DataAnnotations;

namespace Discord.Models.DTOs;

/// <summary>
/// DTO for refreshing an access token.
/// </summary>
public class RefreshTokenDto
{
    /// <summary>
    /// Refresh token obtained during login or registration
    /// </summary>
    /// <example>base64encodedrefreshtoken...</example>
    [Required(ErrorMessage = "Le refresh token est requis")]
    public string RefreshToken { get; set; } = string.Empty;
}

