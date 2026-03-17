using api.Dtos;

namespace api.Services.Provided;

public interface IUserService
{
    UserDTO GetUserById(string externalUserId);
    UserDTO UpdateUser(string externalUserId, UserDTO userDto);
}
