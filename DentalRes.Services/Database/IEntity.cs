namespace DentalRes.Services.Database;

/// <summary>
/// Implemented by every database entity, so generic services can find records by their key.
/// </summary>
public interface IEntity
{
    int Id { get; }
}
