
using System;

namespace Egomet.Application.Interfaces;

/// <summary>
/// Defines access to the current request's correlation ID.
/// </summary>
public interface ICorrelationContext
{
    string? CorrelationId { get; }

    void Set(string correlationId);

    void Reset();
}