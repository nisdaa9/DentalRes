namespace DentalRes.Services.Database;

/// <summary>
/// User account. Administrators and patients share this table; the role decides what they can do.
/// </summary>
public class User : IEntity
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    /// <summary>PBKDF2 hash in the format produced by <see cref="Security.PasswordHasher"/>.</summary>
    public string PasswordHash { get; set; } = null!;

    /// <summary>Blocked users cannot log in; set by the administrator.</summary>
    public bool IsBlocked { get; set; }

    public DateTime RegisteredAt { get; set; }

    public ICollection<UserRole> UserRoles { get; set; } = [];
}
