
using System;

namespace Egomet.Core.Interfaces;

/// <summary>
/// Defines a domain entity with a strongly typed identifier.
/// </summary>
/// 
/// <typeparam name="TId">
/// The type of the entity identifier.
/// </typeparam>
public interface IEntity<TId>
{
    TId Id { get; }
}