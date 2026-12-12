
using System;
using System.Security.Cryptography;

namespace Egomet.Infrastructure.Common;

/// <summary>
/// Provides cryptographically secure random string generation
/// using a predefined set of characters.
/// </summary>
public static class RandomStringGenerator
{
    public const string Characters =
        "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

    public const int MaxLength = 256;

    public static string Generate(int length = 8)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(length);

        ArgumentOutOfRangeException.ThrowIfGreaterThan(length, MaxLength);

        var generated = new char[length];

        for (int i = 0; i < length; i++)
        {
            int index = RandomNumberGenerator.GetInt32(
                Characters.Length);

            generated[i] = Characters[index];
        }

        return new string(generated);
    }
}