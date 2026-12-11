
using System;
using Egomet.Application.Interfaces;

namespace Egomet.Infrastructure.CrossCutting;

/// <summary>
/// Provides an asynchronous-flow-aware context for storing
/// and accessing the current correlation ID.
/// </summary>
public sealed class CorrelationContext
    : ICorrelationContext
{
    private static readonly AsyncLocal<string?> correlation
        = new();

    public string? CorrelationId
        => correlation.Value;

    public void Set(string correlationId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(correlationId);

        correlationId = correlationId.Trim();

        correlation.Value = correlationId;
    }

    public void Reset()
    {
        correlation.Value = null;
    }
}
