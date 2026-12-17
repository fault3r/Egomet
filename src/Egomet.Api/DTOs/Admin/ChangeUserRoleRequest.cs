using System.ComponentModel.DataAnnotations;

namespace Egomet.Api.DTOs.Admin;

/// <summary>Role assigned to a user by an administrator.</summary>
public sealed record ChangeUserRoleRequest
{
    [Required]
    public required string Role { get; init; }
}
