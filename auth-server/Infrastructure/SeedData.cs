using AuthServer.Models;
using System.Security.Cryptography;
using System.Text;

namespace AuthServer.Infrastructure;

public static class SeedData
{
    public static void Initialize(AuthDbContext context)
    {
        if (context.Users.Any())
        {
            return; // DB has been seeded
        }

        // Create test users
        var users = new List<AuthUser>
        {
            new AuthUser
            {
                Id = "user-001",
                Username = "testuser",
                Email = "test@example.com",
                FullName = "Test User",
                PasswordHash = HashPassword("password123"),
                CreatedAt = DateTime.UtcNow
            },
            new AuthUser
            {
                Id = "user-002",
                Username = "alice",
                Email = "alice@example.com",
                FullName = "Alice Smith",
                PasswordHash = HashPassword("alice123"),
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Users.AddRange(users);
        context.SaveChanges();
    }

    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }
}
