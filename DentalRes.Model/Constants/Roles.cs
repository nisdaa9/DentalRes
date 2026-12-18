namespace DentalRes.Model.Constants;

/// <summary>
/// Role names used in [Authorize(Roles = ...)] attributes, JWT claims and the seed data.
/// Keeping them in one place guarantees that all three always match.
/// </summary>
public static class Roles
{
    public const string Admin = "Admin";
    public const string Patient = "Patient";
}
