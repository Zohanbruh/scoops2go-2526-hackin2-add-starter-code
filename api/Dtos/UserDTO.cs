namespace api.Dtos;

public record UserDTO(
    long Id,
    string Username,
    string Email,
    string FullName,
    string FavouriteFlavour,
    DateTime CreatedAt
);
