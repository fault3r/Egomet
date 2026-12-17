namespace Egomet.Application.Abstractions.Authentication;

public interface IAccessTokenService
{
    string Generate(string sessionId, string userId, string role);
}
