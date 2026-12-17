
using System;
using System.Security.Cryptography;
using System.Text;
using Egomet.Application.Abstractions.Authentication;
using Egomet.Infrastructure.Common;

namespace Egomet.Infrastructure.Security.Authentication;

/// <summary>
/// Implements refresh token generation, hashing
/// and verification using SHA-256.
/// </summary>
public sealed class Sha256RefreshTokenService
    : IRefreshTokenService
{
    private const int RefreshTokenLength = 50;

    public string Generate()
    {
        return RandomStringGenerator
            .Generate(length: RefreshTokenLength);
    }

    public string ComputeHash(string raw)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(raw);

        byte[] hash = SHA256.HashData(
            Encoding.UTF8.GetBytes(raw)
        );

        return Convert.ToBase64String(hash);
    }

    public bool Verify(string raw, string hash)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(raw);
        ArgumentException.ThrowIfNullOrWhiteSpace(hash);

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