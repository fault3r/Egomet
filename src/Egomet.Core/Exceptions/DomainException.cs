
using System;

namespace Egomet.Core.Exceptions;

/// <summary>
/// Represents an exception caused by a domain-level rule violation.
/// </summary>
public class DomainException
    : Exception
{
    public DomainException(
        string message)
        : base(message)
    { }

    public DomainException(
        string message,
        Exception innerException)
        : base(message, innerException)
    { }
}