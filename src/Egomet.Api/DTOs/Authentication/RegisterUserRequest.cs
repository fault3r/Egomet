using System.ComponentModel.DataAnnotations;

namespace Egomet.Api.DTOs.Authentication;

/// <summary>Credentials and profile details for account registration.</summary>
public sealed record RegisterUserRequest
{
    [Required, EmailAddress, MaxLength(254)]
    public required string Email { get; init; }

    [Required, MinLength(8), MaxLength(128)]
    public required string Password { get; init; }

    [Required, MaxLength(100)]
    public required string FullName { get; init; }
}
