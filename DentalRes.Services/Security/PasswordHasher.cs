using System.Globalization;
using System.Security.Cryptography;

namespace DentalRes.Services.Security;

/// <summary>
/// Password hashing with PBKDF2 (HMAC-SHA512) and a random salt per password.
/// Stored format: "{iterations}.{salt base64}.{hash base64}", so the iteration count can be raised
/// later without invalidating existing passwords. Used by both registration and the seed data,
/// which keeps all stored hashes in the same format.
/// </summary>
public static class PasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 64;

    // OWASP recommendation for PBKDF2-HMAC-SHA512.
    private const int Iterations = 210_000;

    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA512;

    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);

        return string.Join('.',
            Iterations.ToString(CultureInfo.InvariantCulture),
            Convert.ToBase64String(salt),
            Convert.ToBase64String(hash));
    }

    public static bool Verify(string password, string storedHash)
    {
        var parts = storedHash.Split('.');
        if (parts.Length != 3 ||
            !int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var iterations) ||
            iterations <= 0)
        {
            return false;
        }

        byte[] salt;
        byte[] expectedHash;
        try
        {
            salt = Convert.FromBase64String(parts[1]);
            expectedHash = Convert.FromBase64String(parts[2]);
        }
        catch (FormatException)
        {
            return false;
        }

        var actualHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, Algorithm, expectedHash.Length);

        // Constant-time comparison, so the response time does not reveal how many bytes matched.
        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }
}
