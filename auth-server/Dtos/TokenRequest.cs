namespace AuthServer.Dtos;

/// <summary>
/// Request for exchanging authorization code for access token.
/// This is part of the OAuth 2.0 Authorization Code Flow.
/// </summary>
public record TokenRequest(
    string Code,
    string RedirectUri
);
