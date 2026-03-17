namespace AuthServer.Dtos;

public record RegisterRequest(
    string Username,
    string Email,
    string FullName,
    string Password
);
