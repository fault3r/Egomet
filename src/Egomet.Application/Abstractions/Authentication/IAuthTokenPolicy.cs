namespace Egomet.Application.Abstractions.Authentication;

public interface IAuthTokenPolicy
{
    TimeSpan AccessTokenLifetime { get; }
    TimeSpan RefreshTokenLifetime { get; }
}
