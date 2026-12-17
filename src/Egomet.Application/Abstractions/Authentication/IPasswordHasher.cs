namespace Egomet.Application.Abstractions.Authentication;

public interface IPasswordHasher
{
    string Compute(string raw);
    bool Verify(string raw, string hash);
    string DummyHash { get; }
}
