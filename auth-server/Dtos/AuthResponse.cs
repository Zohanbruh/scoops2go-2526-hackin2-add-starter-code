namespace AuthServer.Dtos;

public record AuthResponse(
    bool Success,
    string Message,
    string? Token = null,
    string? UserId = null
);
