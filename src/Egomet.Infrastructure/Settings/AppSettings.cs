
using System;

namespace Egomet.Infrastructure.Settings;

/// <summary>
/// Defines application configuration settings,
/// including its name, description, and version.
/// </summary>
public sealed class AppSettings
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public float Version { get; init; }
}
