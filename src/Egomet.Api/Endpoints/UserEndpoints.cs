using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Egomet.Api.DTOs;
using Egomet.Api.DTOs.Users;
using Egomet.Application.Exceptions;
using Egomet.Application.UseCases.Users.UpdateUserProfileUseCase;
using Egomet.Application.UseCases.Users.UserProfileUseCase;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Egomet.Api.Endpoints;

public static class UserEndpoints
{
    public static RouteGroupBuilder MapUserEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/users")
            .WithTags("Users")
            .RequireAuthorization();

        group.MapGet(
                "/{userId}",
                async Task<Results<Ok<UserResponse>, ForbidHttpResult>> (
                    string userId,
                    ClaimsPrincipal principal,
                    ISender sender,
                    CancellationToken cancellationToken) =>
                {
                    if (!principal.IsInRole("admin") &&
                        !string.Equals(
                            userId,
                            GetUserId(principal),
                            StringComparison.OrdinalIgnoreCase))
                        return TypedResults.Forbid();

                    var user = await sender.Send(
                        new GetUserProfileQuery(userId),
                        cancellationToken);
                    return TypedResults.Ok(ApiDtoMapper.ToResponse(user));
                })
            .WithName("GetUserProfile")
            .WithSummary("Get a user profile")
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status403Forbidden);

        group.MapGet(
                "/me",
                async Task<Ok<UserResponse>> (
                    ClaimsPrincipal principal,
                    ISender sender,
                    CancellationToken cancellationToken) =>
                {
                    var userId = GetUserId(principal);
                    var user = await sender.Send(
                        new GetUserProfileQuery(userId),
                        cancellationToken);
                    return TypedResults.Ok(ApiDtoMapper.ToResponse(user));
                })
            .WithName("GetCurrentUser")
            .WithSummary("Get the current user's profile")
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPut(
                "/me",
                async Task<Ok<UserResponse>> (
                    UpdateUserProfileRequest request,
                    ClaimsPrincipal principal,
                    ISender sender,
                    CancellationToken cancellationToken) =>
                {
                    var user = await sender.Send(
                        new UpdateUserProfileCommand(
                            GetUserId(principal),
                            request.FullName),
                        cancellationToken);
                    return TypedResults.Ok(ApiDtoMapper.ToResponse(user));
                })
            .WithName("UpdateCurrentUser")
            .WithSummary("Update the current user's full name")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status404NotFound);

        return group;
    }

    internal static string GetUserId(ClaimsPrincipal principal)
        => principal.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? throw new UnauthorizedException(
                "The authentication token does not identify a user.");
}
