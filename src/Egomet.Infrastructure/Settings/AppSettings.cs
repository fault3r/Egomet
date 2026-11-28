
using System;

namespace Egomet.Infrastructure.Settings;

public sealed class AppSettings
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public float Version { get; init; }
}
