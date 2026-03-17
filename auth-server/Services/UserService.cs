using AuthServer.Infrastructure;
using AuthServer.Models;
using System.Security.Cryptography;
using System.Text;

namespace AuthServer.Services;

public class UserService : IUserService
{
    private readonly AuthDbContext _context;

    public UserService(AuthDbContext context)
    {
        _context = context;
    }

    public AuthUser? GetByUsername(string username)
    {
        return _context.Users.FirstOrDefault(u => u.Username == username);
    }

    public AuthUser? GetById(string id)
    {
        return _context.Users.Find(id);
    }

    public AuthUser Create(string username, string email, string fullName, string password)
    {
        var user = new AuthUser
        {
            Id = Guid.NewGuid().ToString(),
            Username = username,
            Email = email,
            FullName = fullName,
            PasswordHash = HashPassword(password),
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        _context.SaveChanges();

        return user;
    }

    public bool VerifyPassword(AuthUser user, string password)
    {
        var hash = HashPassword(password);
        return user.PasswordHash == hash;
    }

    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }
}
