
using System;

namespace Egomet.Core.Security;

/// <summary>
/// Defines operations for securely hashing passwords and verifying
/// them against stored hashes.
/// </summary>
public interface IPasswordHasher
{
    string Compute(string raw);

    bool Verify(string raw, string hash);

    string DummyHash { get; }
}