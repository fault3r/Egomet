
using System;

namespace Egomet.Core.Security;

/// <summary>
/// Defines operations for hashing and verifying refresh tokens.
/// </summary>
public interface IRefreshTokenHasher
{
    string Compute(string raw);

    bool Verify(
        string raw,
        string hash
    );
}