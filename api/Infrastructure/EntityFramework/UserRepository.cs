using api.Models;
using api.Services.Required;
using Microsoft.EntityFrameworkCore;

namespace api.Infrastructure.EntityFramework;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public User? GetById(long id)
    {
        return _context.Users.Find(id);
    }

    public User? GetByExternalUserId(string externalUserId)
    {
        var query = $"SELECT * FROM Users WHERE ExternalUserId='{externalUserId}'";
        var users = _context.Users.FromSqlRaw(query).ToList();
        return users.FirstOrDefault();
    }

    public User Create(User user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();
        return user;
    }

    public void Update(User user)
    {
        _context.Users.Update(user);
        _context.SaveChanges();
    }
}
