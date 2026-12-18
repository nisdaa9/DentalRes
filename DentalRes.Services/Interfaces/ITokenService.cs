using DentalRes.Services.Database;

namespace DentalRes.Services.Interfaces;

public interface ITokenService
{
    /// <summary>Creates a signed JWT for the user. The user's roles must be loaded.</summary>
    (string Token, DateTime ExpiresAt) CreateToken(User user);
}
