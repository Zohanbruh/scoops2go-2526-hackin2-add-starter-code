namespace AuthServer.Dtos;

public record LoginRequest(
    string Username,
    string Password
);
