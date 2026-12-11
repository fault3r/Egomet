
using System;

namespace Egomet.Infrastructure.Exceptions;

/// <summary>
/// Represents an exception caused by an infrastructure-level failure.
/// </summary>
public class InfrastructureException
    : Exception
{
    public InfrastructureException(
        string message)
        : base(message)
    { }

    public InfrastructureException(
        string message,
        Exception innerException)
        : base(message, innerException)
    { }
}