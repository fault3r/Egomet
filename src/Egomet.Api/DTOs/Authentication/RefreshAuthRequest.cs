using System.ComponentModel.DataAnnotations;

namespace Egomet.Api.DTOs.Authentication;

/// <summary>Session and refresh-token values used to rotate credentials.</summary>
public sealed record RefreshAuthRequest
{
    [Required, MaxLength(64)]
    public required string SessionId { get; init; }

    [Required, MaxLength(256)]
    public required string RefreshToken { get; init; }
}
