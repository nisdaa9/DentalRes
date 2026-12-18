namespace DentalRes.Services.Database;

public class Role : IEntity
{
    public int Id { get; set; }

    /// <summary>One of the names in <see cref="DentalRes.Model.Constants.Roles"/>.</summary>
    public string Name { get; set; } = null!;

    public ICollection<UserRole> UserRoles { get; set; } = [];
}
