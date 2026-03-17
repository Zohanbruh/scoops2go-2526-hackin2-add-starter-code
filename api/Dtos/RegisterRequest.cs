namespace api.Dtos;

public record RegisterRequest(
    string Username,
    string Email,
    string FullName,
    string Password
);
