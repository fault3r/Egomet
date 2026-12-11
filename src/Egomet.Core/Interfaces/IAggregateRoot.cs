
using System;

namespace Egomet.Core.Interfaces;

/// <summary>
/// Defines an aggregate root with a strongly typed identifier.
/// </summary>
/// 
/// <typeparam name="TId">
/// The type of the aggregate identifier.
/// </typeparam>
public interface IAggregateRoot<TId>
{
    TId Id { get; }
}
