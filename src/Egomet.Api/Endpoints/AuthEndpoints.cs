using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Egomet.Api.DTOs;
using Egomet.Api.DTOs.Authentication;
using Egomet.Api.DTOs.Users;
using Egomet.Application.Exceptions;
using Egomet.Application.UseCases.Auth.LoginUserUseCase;
using Egomet.Application.UseCases.Auth.LogoutUserUseCase;
using Egomet.Application.UseCases.Auth.RefreshAuthUseCase;
using Egomet.Application.UseCases.Auth.RegisterUserUseCase;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Egomet.Api.Endpoints;

public static class AuthEndpoints
{
    public static RouteGroupBuilder MapAuthEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/auth").WithTags("Authentication");

        group.MapPost(
                "/register",
                async Task<Created<UserResponse>> (
                    RegisterUserRequest request,
                    ISender sender,
                    CancellationToken cancellationToken) =>
                {
                    var user = await sender.Send(
                        new RegisterUserCommand(
                            request.Email,
                            request.Password,
                            request.FullName),
                        cancellationToken);
                    return TypedResults.Created(
                        $"/api/users/{user.Id}",
                        ApiDtoMapper.ToResponse(user));
                })
            .WithName("RegisterUser")
            .WithSummary("Register a new Pending user")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPost(
                "/login",
                async Task<Ok<AuthenticationResponse>> (
                    LoginUserRequest request,
                    HttpContext context,
                    ISender sender,
                    CancellationToken cancellationToken) =>
                {
                    var ipAddress = context.Connection.RemoteIpAddress?.ToString()
                        ?? "unknown";
                    var data = await sender.Send(
                        new LoginUserCommand(
                            request.Email,
                            request.Password,
                            request.DeviceId,
                            ipAddress),
                        cancellationToken);
                    return TypedResults.Ok(ApiDtoMapper.ToResponse(data));
                })
            .WithName("LoginUser")
            .WithSummary("Authenticate an active user")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapPost(
                "/refresh",
                async Task<Ok<AuthenticationResponse>> (
                    RefreshAuthRequest request,
                    ISender sender,
                    CancellationToken cancellationToken) =>
                {
                    var data = await sender.Send(
                        new RefreshAuthCommand(
                            request.SessionId,
                            request.RefreshToken),
                        cancellationToken);
                    return TypedResults.Ok(ApiDtoMapper.ToResponse(data));
                })
            .WithName("RefreshAuthentication")
            .WithSummary("Rotate a refresh token")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapPost(
                "/logout",
                async Task<NoContent> (
                    ClaimsPrincipal principal,
                    ISender sender,
                    CancellationToken cancellationToken) =>
                {
                    var sessionId = principal.FindFirstValue(
                        JwtRegisteredClaimNames.Sid)
                        ?? throw new UnauthorizedException(
                            "The authentication session is invalid.");
                    await sender.Send(
                        new LogoutUserCommand(sessionId),
                        cancellationToken);
                    return TypedResults.NoContent();
                })
            .RequireAuthorization()
            .WithName("LogoutUser")
            .WithSummary("Invalidate the current session")
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        return group;
    }
}
