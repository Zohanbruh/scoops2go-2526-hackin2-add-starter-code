using api.Models;

namespace api.Services.Required;

public interface IUserRepository
{
    User? GetById(long id);
    User? GetByExternalUserId(string externalUserId);
    User Create(User user);
    void Update(User user);
}
