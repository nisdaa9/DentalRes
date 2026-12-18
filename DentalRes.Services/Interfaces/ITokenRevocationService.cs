namespace DentalRes.Services.Interfaces;

public interface ITokenRevocationService
{
    /// <summary>Revokes the token of the current request (logout).</summary>
    Task RevokeCurrentTokenAsync(CancellationToken cancellationToken = default);

    /// <summary>Checked on every authenticated request; answered from the cache when possible.</summary>
    Task<bool> IsRevokedAsync(string jti, CancellationToken cancellationToken = default);
}
