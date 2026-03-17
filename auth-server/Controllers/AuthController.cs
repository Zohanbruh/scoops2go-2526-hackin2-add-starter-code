using AuthServer.Dtos;
using AuthServer.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuthServer.Controllers;

/// <summary>
/// Okra Authentication Server - Provides OAuth 2.0 and direct authentication endpoints.
/// Okra: From agricultural roots to enterprise IAM.
/// </summary>
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ITokenService _tokenService;

    public AuthController(IUserService userService, ITokenService tokenService)
    {
        _userService = userService;
        _tokenService = tokenService;
    }

    /// <summary>
    /// Direct login endpoint (for API clients that don't use OAuth flow).
    /// Returns JWT token directly.
    /// </summary>
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new AuthResponse(false, "Username and password are required."));
        }

        var user = _userService.GetByUsername(request.Username);
        if (user == null || !_userService.VerifyPassword(user, request.Password))
        {
            return Unauthorized(new AuthResponse(false, "Invalid username or password."));
        }

        var token = _tokenService.GenerateJwtToken(user.Id, user.Username, user.Email);

        return Ok(new AuthResponse(true, "Login successful.", token, user.Id));
    }

    /// <summary>
    /// Direct registration endpoint (for API clients that don't use OAuth flow).
    /// Creates user and returns JWT token.
    /// </summary>
    [HttpPost("register")]
    public IActionResult Register([FromBody] RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || 
            string.IsNullOrWhiteSpace(request.Email) || 
            string.IsNullOrWhiteSpace(request.FullName) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new AuthResponse(false, "All fields are required."));
        }

        // Check if username already exists
        if (_userService.GetByUsername(request.Username) != null)
        {
            return Conflict(new AuthResponse(false, "Username already exists."));
        }

        var user = _userService.Create(request.Username, request.Email, request.FullName, request.Password);
        var token = _tokenService.GenerateJwtToken(user.Id, user.Username, user.Email);

        return Ok(new AuthResponse(true, "Registration successful.", token, user.Id));
    }

    /// <summary>
    /// OAuth 2.0 Authorization endpoint.
    /// Authenticates user and returns authorization code.
    /// </summary>
    [HttpPost("authorize")]
    public IActionResult Authorize([FromBody] LoginRequest request, [FromQuery] string? redirect_uri)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new AuthResponse(false, "Username and password are required."));
        }

        var user = _userService.GetByUsername(request.Username);
        if (user == null || !_userService.VerifyPassword(user, request.Password))
        {
            return Unauthorized(new AuthResponse(false, "Invalid username or password."));
        }

        // Generate authorization code
        var code = _tokenService.GenerateAuthorizationCode(user.Id);

        // In a real OAuth flow, redirect to redirect_uri with code
        // For now, return the code in the response
        return Ok(new { code, redirect_uri });
    }

    /// <summary>
    /// OAuth 2.0 Token endpoint.
    /// Exchanges authorization code for access token.
    /// </summary>
    [HttpPost("token")]
    public IActionResult Token([FromBody] TokenRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return BadRequest(new AuthResponse(false, "Authorization code is required."));
        }

        var userId = _tokenService.ValidateAuthorizationCode(request.Code);
        if (userId == null)
        {
            return Unauthorized(new AuthResponse(false, "Invalid or expired authorization code."));
        }

        var user = _userService.GetById(userId);
        if (user == null)
        {
            return NotFound(new AuthResponse(false, "User not found."));
        }

        var token = _tokenService.GenerateJwtToken(user.Id, user.Username, user.Email);

        return Ok(new AuthResponse(true, "Token generated successfully.", token, user.Id));
    }
}
