using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Discord.Models.DTOs;
using Discord.Services;

namespace Discord.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Registers a new user and returns authentication tokens.
    /// </summary>
    /// <param name="registerDto">Registration information (username, email, password)</param>
    /// <returns>Authentication tokens (accessToken and refreshToken)</returns>
    /// <response code="200">Registration succeeded</response>
    /// <response code="400">Validation error or user already exists</response>
    /// <response code="500">Server error</response>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(TokenResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TokenResponseDto>> Register([FromBody] RegisterDto registerDto)
    {
        try
        {
            var result = await _authService.RegisterAsync(registerDto);
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de l'enregistrement");
            return StatusCode(500, new { message = "Une erreur est survenue lors de l'enregistrement" });
        }
    }

    /// <summary>
    /// Logs in a user and returns authentication tokens.
    /// </summary>
    /// <param name="loginDto">Credentials (emailOrUsername, password)</param>
    /// <returns>Authentication tokens (accessToken and refreshToken)</returns>
    /// <response code="200">Login succeeded</response>
    /// <response code="401">Invalid credentials</response>
    /// <response code="500">Server error</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(TokenResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TokenResponseDto>> Login([FromBody] LoginDto loginDto)
    {
        try
        {
            var result = await _authService.LoginAsync(loginDto);
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la connexion");
            return StatusCode(500, new { message = "Une erreur est survenue lors de la connexion" });
        }
    }

    /// <summary>
    /// Refreshes the access token using a valid refresh token.
    /// </summary>
    /// <param name="refreshTokenDto">Refresh token</param>
    /// <returns>New authentication tokens</returns>
    /// <response code="200">Tokens refreshed successfully</response>
    /// <response code="401">Refresh token is invalid or expired</response>
    /// <response code="500">Server error</response>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(TokenResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TokenResponseDto>> RefreshToken([FromBody] RefreshTokenDto refreshTokenDto)
    {
        try
        {
            var result = await _authService.RefreshTokenAsync(refreshTokenDto.RefreshToken);
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors du rafraîchissement du token");
            return StatusCode(500, new { message = "Une erreur est survenue lors du rafraîchissement du token" });
        }
    }

    /// <summary>
    /// Revokes a refresh token (logout). Requires authentication.
    /// </summary>
    /// <param name="refreshTokenDto">Refresh token to revoke</param>
    /// <returns>Confirmation message</returns>
    /// <response code="200">Token revoked successfully</response>
    /// <response code="400">Invalid token</response>
    /// <response code="401">Unauthenticated</response>
    /// <response code="500">Server error</response>
    [HttpPost("revoke")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> RevokeToken([FromBody] RefreshTokenDto refreshTokenDto)
    {
        try
        {
            var result = await _authService.RevokeTokenAsync(refreshTokenDto.RefreshToken);
            if (result)
            {
                return Ok(new { message = "Token révoqué avec succès" });
            }
            return BadRequest(new { message = "Token invalide" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la révocation du token");
            return StatusCode(500, new { message = "Une erreur est survenue lors de la révocation du token" });
        }
    }

    /// <summary>
    /// Gets information about the currently authenticated user.
    /// </summary>
    /// <returns>User information (Id, Username, Email)</returns>
    /// <response code="200">User information returned</response>
    /// <response code="401">Unauthenticated</response>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult GetCurrentUser()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        var username = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value;
        var email = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value;

        return Ok(new
        {
            Id = userId,
            Username = username,
            Email = email
        });
    }

    /// <summary>
    /// Verifies whether the current access token is valid.
    /// </summary>
    /// <returns>An object indicating whether the token is valid</returns>
    /// <response code="200">Valid token</response>
    /// <response code="401">Invalid or expired token</response>
    [HttpGet("validate")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> ValidateToken()
    {
        // If this action is reached, the token has already been validated by JWT middleware
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (userId == null)
        {
            return Unauthorized(new { isSuccess = false, message = "Utilisateur non trouvé" });
        }

        try
        {
            var user = await _authService.GetUserByIdAsync(int.Parse(userId));

            var userDto = new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                CreatedAt = user.CreatedAt
            };

            return Ok(new
            {
                IsSuccess = true,
                User = userDto
            });
        }
        catch (InvalidOperationException ex)
        {
            return Unauthorized(new { isSuccess = false, message = ex.Message });
        }


    }
}

