
using System;
using System.Security.Claims;

namespace Egomet.Core.Security.Authentication;

/// <summary>
/// Defines operations for generating, validating
/// and managing access and refresh tokens.
/// </summary>
public interface ITokenService
{
    string GenerateAccessToken(
        string sessionId,
        string userId,
        string role
    );

    ClaimsPrincipal? ReadAccessTokenClaims(
        string token
    );

    string GenerateRefreshToken();

    string ComputeRefreshTokenHash(
        string raw
    );

    bool VerifyRefreshToken(
        string raw,
        string hash
    );
}
