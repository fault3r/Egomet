using Egomet.Api.DTOs;
using Egomet.Api.DTOs.Admin;
using Egomet.Api.DTOs.Users;
using Egomet.Application.UseCases.Admin.ChangeUserRoleUseCase;
using Egomet.Application.UseCases.Admin.ChangeUserStatusUseCase;
using Egomet.Application.UseCases.Admin.GetUserUseCase;
using Egomet.Application.UseCases.Admin.ListUsersUseCase;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Egomet.Api.Endpoints;

public static class AdminUserEndpoints
{
    public static RouteGroupBuilder MapAdminUserEndpoints(
        this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/admin/users")
            .WithTags("Admin users")
            .RequireAuthorization(policy => policy.RequireRole("admin"));

        group.MapGet(
                "/",
                async Task<Ok<IReadOnlyList<UserResponse>>> (
                    int? skip,
                    int? take,
                    ISender sender,
                    CancellationToken cancellationToken) =>
                {
                    var users = await sender.Send(
                        new ListUsersQuery(skip ?? 0, take ?? 50),
                        cancellationToken);
                    return TypedResults.Ok<IReadOnlyList<UserResponse>>(
                        users.Select(ApiDtoMapper.ToResponse).ToArray());
                })
            .WithName("ListUsers")
            .WithSummary("List users (administrator only)")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        group.MapGet(
                "/{userId}",
                async Task<Ok<UserResponse>> (
                    string userId,
                    ISender sender,
                    CancellationToken cancellationToken) =>
                {
                    var user = await sender.Send(
                        new GetUserQuery(userId),
                        cancellationToken);
                    return TypedResults.Ok(ApiDtoMapper.ToResponse(user));
                })
            .WithName("GetUser")
            .WithSummary("Get a user by ID (administrator only)")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        group.MapPut(
                "/{userId}/role",
                async Task<Ok<UserResponse>> (
                    string userId,
                    ChangeUserRoleRequest request,
                    ISender sender,
                    CancellationToken cancellationToken) =>
                {
                    var user = await sender.Send(
                        new ChangeUserRoleCommand(userId, request.Role),
                        cancellationToken);
                    return TypedResults.Ok(ApiDtoMapper.ToResponse(user));
                })
            .WithName("ChangeUserRole")
            .WithSummary("Change a user's role (administrator only)")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        group.MapPut(
                "/{userId}/status",
                async Task<Ok<UserResponse>> (
                    string userId,
                    ChangeUserStatusRequest request,
                    ISender sender,
                    CancellationToken cancellationToken) =>
                {
                    var user = await sender.Send(
                        new ChangeUserStatusCommand(userId, request.Status),
                        cancellationToken);
                    return TypedResults.Ok(ApiDtoMapper.ToResponse(user));
                })
            .WithName("ChangeUserStatus")
            .WithSummary("Activate or lock a user (administrator only)")
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        return group;
    }
}
