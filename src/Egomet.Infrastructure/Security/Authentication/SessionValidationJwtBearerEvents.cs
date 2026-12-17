using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Egomet.Application.Abstractions.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Egomet.Infrastructure.Security.Authentication;

public sealed class SessionValidationJwtBearerEvents(
    ISessionService sessions) : JwtBearerEvents
{
    public override async Task TokenValidated(
        TokenValidatedContext context)
    {
        var principal = context.Principal;
        var sessionId = principal?.FindFirstValue(JwtRegisteredClaimNames.Sid);
        var userId = principal?.FindFirstValue(JwtRegisteredClaimNames.Sub);

        if (string.IsNullOrWhiteSpace(sessionId) ||
            string.IsNullOrWhiteSpace(userId) ||
            !await sessions.ExistsAsync(
                sessionId,
                context.HttpContext.RequestAborted))
        {
            context.Fail("The authentication session is invalid.");
        }
    }
}
