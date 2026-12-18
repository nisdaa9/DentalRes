namespace DentalRes.Services.Database;

/// <summary>
/// Many-to-many link between users and roles; the pair (UserId, RoleId) is the primary key.
/// </summary>
public class UserRole
{
    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public int RoleId { get; set; }

    public Role Role { get; set; } = null!;
}
