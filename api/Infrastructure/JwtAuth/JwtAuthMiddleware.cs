using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text.Json;
using api.Services.Required;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;

namespace api.Infrastructure.JwtAuth;

/// <summary>
/// Middleware that validates incoming JWTs from the Auth Server and stores the external user id on the context.
/// </summary>
public class JwtAuthMiddleware
{
    private readonly RequestDelegate _next;

    public JwtAuthMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IAuthenticationService authService)
    {
        var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
        var token = authHeader?.Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase);

        if (!string.IsNullOrWhiteSpace(token))
        {
            var externalUserId = await authService.ValidateTokenAsync(token);
            if (!string.IsNullOrWhiteSpace(externalUserId))
            {
                context.Items["UserId"] = externalUserId;
            }
        }

        await _next(context);
    }
}

/// <summary>
/// Validates JWTs against the Auth Server's JWKS public key.
/// </summary>
public class JwtAuthenticationService : IAuthenticationService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    private static RsaSecurityKey? _cachedKey;
    private static DateTime _cacheExpiryUtc = DateTime.MinValue;

    public JwtAuthenticationService(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task<string?> ValidateTokenAsync(string token)
    {
        var signingKey = await GetPublicKeyAsync();
        if (signingKey == null)
        {
            return null;
        }

        try
        {
            var handler = new JwtSecurityTokenHandler();
            var principal = handler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = signingKey,
                ValidateIssuer = true,
                ValidIssuer = _configuration["Auth:Issuer"] ?? "OkraAuthServer",
                ValidateAudience = true,
                ValidAudience = _configuration["Auth:Audience"] ?? "Scoops2GoAPI",
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            }, out _);

            return principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
        catch
        {
            return null;
        }
    }

    private async Task<RsaSecurityKey?> GetPublicKeyAsync()
    {
        if (_cachedKey != null && DateTime.UtcNow < _cacheExpiryUtc)
        {
            return _cachedKey;
        }

        try
        {
            var client = _httpClientFactory.CreateClient("AuthServer");
            var json = await client.GetStringAsync("/.well-known/jwks.json");
            var jwks = JsonSerializer.Deserialize<JwksResponse>(json);
            var key = jwks?.keys?.FirstOrDefault();
            if (key == null || string.IsNullOrWhiteSpace(key.n) || string.IsNullOrWhiteSpace(key.e))
            {
                return null;
            }

            var rsa = RSA.Create();
            rsa.ImportParameters(new RSAParameters
            {
                Modulus = Base64UrlEncoder.DecodeBytes(key.n),
                Exponent = Base64UrlEncoder.DecodeBytes(key.e)
            });

            _cachedKey = new RsaSecurityKey(rsa)
            {
                KeyId = key.kid
            };
            _cacheExpiryUtc = DateTime.UtcNow.AddHours(1);
            return _cachedKey;
        }
        catch
        {
            return null;
        }
    }

    private class JwksResponse
    {
        public List<JwkKey>? keys { get; set; }
    }

    private class JwkKey
    {
        public string? kty { get; set; }
        public string? use { get; set; }
        public string? kid { get; set; }
        public string? n { get; set; }
        public string? e { get; set; }
    }
}
