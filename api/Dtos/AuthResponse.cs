namespace api.Dtos;

public record AuthResponse(
    bool Success,
    string Message,
    long? UserId,
    string? Token
);
