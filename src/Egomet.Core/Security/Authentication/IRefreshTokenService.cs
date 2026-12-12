
using System;

namespace Egomet.Core.Security.Authentication;

/// <summary>
/// Defines refresh token generation, hashing
/// and verification operations.
/// </summary>
public interface IRefreshTokenService
{
    string Generate();

    string ComputeHash(
        string raw
    );

    bool Verify(
        string raw,
        string hash
    );
}
