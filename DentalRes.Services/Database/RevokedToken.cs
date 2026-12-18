namespace DentalRes.Services.Database;

/// <summary>
/// A JWT that was invalidated by logout before it expired. Identified by its unique id (jti claim).
/// </summary>
public class RevokedToken : IEntity
{
    public int Id { get; set; }

    public string Jti { get; set; } = null!;

    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public DateTime RevokedAt { get; set; }

    /// <summary>When the token would have expired; after that the row is no longer needed.</summary>
    public DateTime ExpiresAt { get; set; }
}
