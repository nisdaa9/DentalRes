using System.Globalization;
using System.Security.Claims;
using DentalRes.Services.Database;
using DentalRes.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.JsonWebTokens;

namespace DentalRes.Services.Auth;

/// <summary>
/// Server-side logout: the token id (jti) is stored in the database, and every request with that
/// token is rejected until the token expires. Lookups are cached, so a normal request does not
/// hit the database each time.
/// </summary>
public class TokenRevocationService(
    DentalResDbContext context,
    IMemoryCache cache,
    IHttpContextAccessor httpContextAccessor) : ITokenRevocationService
{
    // How long a "not revoked" answer may be reused. Logout overwrites the entry immediately,
    // so this only matters for tokens revoked by another API instance.
    private static readonly TimeSpan NotRevokedCacheDuration = TimeSpan.FromMinutes(5);

    public async Task RevokeCurrentTokenAsync(CancellationToken cancellationToken = default)
    {
        var user = httpContextAccessor.HttpContext?.User
            ?? throw new InvalidOperationException("Logout requires an HTTP request.");

        var jti = user.FindFirstValue(JwtRegisteredClaimNames.Jti);
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
        var expires = user.FindFirstValue(JwtRegisteredClaimNames.Exp);
        if (jti is null || userId is null || expires is null)
        {
            throw new InvalidOperationException("The authenticated token is missing the jti, sub or exp claim.");
        }

        var now = DateTime.UtcNow;
        var expiresAt = DateTimeOffset.FromUnixTimeSeconds(long.Parse(expires, CultureInfo.InvariantCulture)).UtcDateTime;

        await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

        // Rows of tokens that have expired anyway are no longer needed.
        await context.RevokedTokens.Where(t => t.ExpiresAt < now).ExecuteDeleteAsync(cancellationToken);

        context.RevokedTokens.Add(new RevokedToken
        {
            Jti = jti,
            UserId = int.Parse(userId, CultureInfo.InvariantCulture),
            RevokedAt = now,
            ExpiresAt = expiresAt
        });
        await context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        cache.Set(CacheKey(jti), true, expiresAt);
    }

    public async Task<bool> IsRevokedAsync(string jti, CancellationToken cancellationToken = default)
    {
        if (cache.TryGetValue(CacheKey(jti), out bool revoked))
        {
            return revoked;
        }

        revoked = await context.RevokedTokens.AnyAsync(t => t.Jti == jti, cancellationToken);
        cache.Set(CacheKey(jti), revoked, NotRevokedCacheDuration);
        return revoked;
    }

    private static string CacheKey(string jti) => $"revoked-token:{jti}";
}
