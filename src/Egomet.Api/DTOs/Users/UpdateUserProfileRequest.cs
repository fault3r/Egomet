using System.ComponentModel.DataAnnotations;

namespace Egomet.Api.DTOs.Users;

/// <summary>Profile fields that the signed-in user may update.</summary>
public sealed record UpdateUserProfileRequest
{
    [Required, MaxLength(100)]
    public required string FullName { get; init; }
}
