namespace api.Models;

public class User
{
    public long Id { get; set; }
    public string ExternalUserId { get; set; } = string.Empty; // User ID from external Auth Server (JWT NameIdentifier claim)
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string FavouriteFlavour { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<Order> Orders { get; set; } = new();
}
