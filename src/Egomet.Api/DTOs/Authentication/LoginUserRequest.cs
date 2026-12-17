using System.ComponentModel.DataAnnotations;

namespace Egomet.Api.DTOs.Authentication;

/// <summary>Credentials and optional device identity for login.</summary>
public sealed record LoginUserRequest
{
    [Required, EmailAddress, MaxLength(254)]
    public required string Email { get; init; }

    [Required, MaxLength(128)]
    public required string Password { get; init; }

    [MaxLength(200)]
    public string? DeviceId { get; init; }
}
