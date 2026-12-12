
using System;
using System.Security.Cryptography;
using System.Text;
using Egomet.Core.Security;

namespace Egomet.Infrastructure.Security;

/// <summary>
/// Implements refresh token hashing and verification using SHA-256.
/// </summary>
public sealed class Sha256RefreshTokenHasher
    : IRefreshTokenHasher
{
    public string Compute(string raw)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(raw);

        byte[] bytes = Encoding.UTF8.GetBytes(raw);
        byte[] hash = SHA256.HashData(bytes);

        return Convert.ToBase64String(hash);
    }

    public bool Verify(string raw, string hash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(raw);

        if (string.IsNullOrWhiteSpace(hash))
            return false;

        try
        {
            byte[] expectedHash = Convert.FromBase64String(hash);
            byte[] actualHash = SHA256.HashData(
                Encoding.UTF8.GetBytes(raw));

            return CryptographicOperations.FixedTimeEquals(
                actualHash,
                expectedHash
            );
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
