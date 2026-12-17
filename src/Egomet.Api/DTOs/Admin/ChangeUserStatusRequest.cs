using System.ComponentModel.DataAnnotations;

namespace Egomet.Api.DTOs.Admin;

/// <summary>Account status assigned to a user by an administrator.</summary>
public sealed record ChangeUserStatusRequest
{
    [Required]
    public required string Status { get; init; }
}
