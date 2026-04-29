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
    /// Enregistre un nouvel utilisateur et retourne les tokens d'authentification
    /// </summary>
    /// <param name="registerDto">Informations d'enregistrement (username, email, password)</param>
    /// <returns>Tokens d'authentification (accessToken et refreshToken)</returns>
    /// <response code="200">Enregistrement réussi, tokens retournés</response>
    /// <response code="400">Erreur de validation ou utilisateur déjà existant</response>
    /// <response code="500">Erreur serveur</response>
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
    /// Connecte un utilisateur et retourne les tokens d'authentification
    /// </summary>
    /// <param name="loginDto">Identifiants de connexion (emailOrUsername, password)</param>
    /// <returns>Tokens d'authentification (accessToken et refreshToken)</returns>
    /// <response code="200">Connexion réussie, tokens retournés</response>
    /// <response code="401">Email/Username ou mot de passe incorrect</response>
    /// <response code="500">Erreur serveur</response>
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
    /// Rafraîchit le token d'accès avec un refresh token valide
    /// </summary>
    /// <param name="refreshTokenDto">Token de rafraîchissement</param>
    /// <returns>Nouveaux tokens d'authentification</returns>
    /// <response code="200">Tokens rafraîchis avec succès</response>
    /// <response code="401">Refresh token invalide ou expiré</response>
    /// <response code="500">Erreur serveur</response>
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
    /// Révoque un refresh token (déconnexion). Nécessite une authentification.
    /// </summary>
    /// <param name="refreshTokenDto">Token de rafraîchissement à révoquer</param>
    /// <returns>Message de confirmation</returns>
    /// <response code="200">Token révoqué avec succès</response>
    /// <response code="400">Token invalide</response>
    /// <response code="401">Non authentifié</response>
    /// <response code="500">Erreur serveur</response>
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
    /// Récupère les informations de l'utilisateur actuellement authentifié
    /// </summary>
    /// <returns>Informations de l'utilisateur (Id, Username, Email)</returns>
    /// <response code="200">Informations utilisateur retournées</response>
    /// <response code="401">Non authentifié</response>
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
    /// Vérifie si le token d'accès actuel est valide.
    /// </summary>
    /// <returns>Un objet indiquant si le token est valide</returns>
    /// <response code="200">Token valide</response>
    /// <response code="401">Token invalide ou expiré</response>
    [HttpGet("validate")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> ValidateToken()
    {
        // Si on est dans cette action, le token a déjà été validé par le middleware JWT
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

