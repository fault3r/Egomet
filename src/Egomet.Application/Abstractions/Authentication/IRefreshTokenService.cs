namespace Egomet.Application.Abstractions.Authentication;

public interface IRefreshTokenService
{
    string Generate();
    string ComputeHash(string raw);
    bool Verify(string raw, string hash);
}
