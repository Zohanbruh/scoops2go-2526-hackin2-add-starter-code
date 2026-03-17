using api.Dtos;
using api.Models;
using api.Services.Required;
using api.Services.Provided;

namespace api.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public UserDTO GetUserById(string externalUserId)
    {
        var user = _userRepository.GetByExternalUserId(externalUserId);
        
        if (user == null)
        {
            user = AutoCreateUser(externalUserId);
        }

        return MapToDto(user);
    }

    private User AutoCreateUser(string externalUserId)
    {
        var newUser = new User
        {
            ExternalUserId = externalUserId,
            Username = $"user_{externalUserId.Substring(0, Math.Min(8, externalUserId.Length))}",
            Email = $"{externalUserId}@scoops2go.local",
            FullName = "Scoops2Go User",
            FavouriteFlavour = string.Empty,
            CreatedAt = DateTime.UtcNow,
            Orders = new List<Order>()
        };

        return _userRepository.Create(newUser);
    }

    public UserDTO UpdateUser(string externalUserId, UserDTO userDto)
    {
        var user = _userRepository.GetByExternalUserId(externalUserId);
        
        if (user == null)
        {
            throw new KeyNotFoundException($"User not found with external ID {externalUserId}");
        }

        // Update user properties
        user.Username = userDto.Username;
        user.Email = userDto.Email;
        user.FullName = userDto.FullName;
        user.FavouriteFlavour = userDto.FavouriteFlavour;

        _userRepository.Update(user);

        return MapToDto(user);
    }

    private static UserDTO MapToDto(User user)
    {
        return new UserDTO(
            user.Id,
            user.Username,
            user.Email,
            user.FullName,
            user.FavouriteFlavour,
            user.CreatedAt
        );
    }
}
