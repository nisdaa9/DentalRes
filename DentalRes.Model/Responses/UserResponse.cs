namespace DentalRes.Model.Responses;

public sealed record UserResponse(
    int Id,
    string FirstName,
    string LastName,
    string Username,
    string Email,
    string? PhoneNumber,
    IReadOnlyList<string> Roles);
