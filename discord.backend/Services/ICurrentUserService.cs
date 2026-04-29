namespace Discord.Services;

/// <summary>
/// Provides information about the currently authenticated user.
/// Infrastructure layer to avoid controllers using HttpContext/claims directly.
/// </summary>
public interface ICurrentUserService
{
    /// <summary>
    /// Current user identifier, or null when unauthenticated.
    /// </summary>
    int? UserId { get; }
}

