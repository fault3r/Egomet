namespace Egomet.Api.DTOs.Users;

/// <summary>Public user information returned by the API.</summary>
public sealed record UserResponse(
    string Id,
    string Email,
    string FullName,
    string Role,
    string Status);
