namespace Discord.Models.DTOs;

/// <summary>
/// Response DTO containing authentication tokens.
/// </summary>
public class TokenResponseDto
{
    /// <summary>
    /// JWT access token (to be used in Authorization header: Bearer {token})
    /// </summary>
    /// <example>eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...</example>
    public string AccessToken { get; set; } = string.Empty;

    /// <summary>
    /// Refresh token (used to obtain a new access token)
    /// </summary>
    /// <example>base64encodedrefreshtoken...</example>
    public string RefreshToken { get; set; } = string.Empty;

    /// <summary>
    /// Access token expiration date and time
    /// </summary>
    /// <example>2024-01-01T12:00:00Z</example>
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// Token type (always "Bearer")
    /// </summary>
    /// <example>Bearer</example>
    public string TokenType { get; set; } = "Bearer";

    /// <summary>
    /// Public information about the signed-in user (no password)
    /// </summary>
    public UserDto? User { get; set; }
}

