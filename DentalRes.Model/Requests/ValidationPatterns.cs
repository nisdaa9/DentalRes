namespace DentalRes.Model.Requests;

/// <summary>
/// Regular expressions shared by all request objects, so the same field is validated the same way everywhere.
/// </summary>
public static class ValidationPatterns
{
    public const string Username = @"^[a-zA-Z0-9._-]{3,50}$";

    public const string Email = @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$";

    // Optional leading +, then 6 to 15 digits that may be separated by single spaces.
    public const string PhoneNumber = @"^\+?\d(?: ?\d){5,14}$";

    // At least 8 characters with at least one letter and one digit.
    public const string Password = @"^(?=.*\p{L})(?=.*\d).{8,100}$";
}
