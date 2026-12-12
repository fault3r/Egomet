
using System;
using System.Security.Claims;

namespace Egomet.Core.Security.Authentication;

/// <summary>
/// Defines JWT access token generation
/// and claims extraction operations.
/// </summary>
public interface IAccessTokenService
{
    string Generate(
        string sessionId,
        string userId,
        string role
    );

    ClaimsPrincipal? ReadClaims(
        string token
    );
}
