namespace DentalRes.Model.Responses;

/// <summary>
/// Returned after a successful login or registration.
/// </summary>
/// <param name="Token">JWT to send in the Authorization header as "Bearer {token}".</param>
/// <param name="ExpiresAt">UTC time after which the token is no longer accepted.</param>
public sealed record AuthResponse(string Token, DateTime ExpiresAt, UserResponse User);
