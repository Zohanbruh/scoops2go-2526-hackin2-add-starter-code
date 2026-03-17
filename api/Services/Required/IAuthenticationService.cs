namespace api.Services.Required;

public interface IAuthenticationService
{
    /// <summary>
    /// Validates a JWT token and returns the external user ID (from NameIdentifier claim) if valid.
    /// </summary>
    /// <param name="token">The JWT token to validate</param>
    /// <returns>The external user ID from the NameIdentifier claim, or null if token is invalid</returns>
    Task<string?> ValidateTokenAsync(string token);
}
