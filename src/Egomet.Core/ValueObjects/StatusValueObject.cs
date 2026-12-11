
using System;
using Egomet.Core.Abstraction;
using Egomet.Core.Exceptions;

namespace Egomet.Core.ValueObjects;

/// <summary>
/// Represents a validated user status with predefined status values.
/// </summary>
public sealed class StatusValueObject
    : ValueObject<StatusValueObject>
{
    public enum StatusType
    {
        Locked = 1,
        Pending = 2,
        Active = 3
    }

    public StatusType Value { get; }

    private StatusValueObject(StatusType value)
    {
        if (!IsValid(value))
            throw new DomainException("Invalid status.");

        Value = value;
    }

    private StatusValueObject(string value)
    {
        if (!TryValidate(value, out var validated))
            throw new DomainException("Invalid status.");

        Value = validated;
    }

    private static bool IsValid(StatusType value)
    {
        return value is (
           StatusType.Locked or
           StatusType.Pending or
           StatusType.Active
        );
    }

    private static bool TryValidate(
        string? value,
        out StatusType validated)
    {
        validated = default;

        if (string.IsNullOrWhiteSpace(value))
            return false;

        if (!Enum.TryParse(
                value: value.Trim(),
                ignoreCase: true,
                result: out StatusType statusType
            ))
            return false;

        if (!IsValid(statusType))
            return false;

        validated = statusType;

        return true;
    }

    public static StatusValueObject From(StatusType statusType)
        => new(statusType);

    public static StatusValueObject Parse(string value)
        => new(value);

    public static bool TryParse(
        string? value,
        out StatusValueObject? status)
    {
        status = null;

        if (!TryValidate(value, out var validated))
            return false;

        status = new(validated);

        return true;
    }

    public bool IsLocked => Value == StatusType.Locked;

    public bool IsPending => Value == StatusType.Pending;

    public bool IsActive => Value == StatusType.Active;

    public override string ToString()
        => Value.ToString().ToLowerInvariant();

    public static implicit operator string(StatusValueObject status)
        => status.ToString();

    public static explicit operator StatusValueObject(string value)
        => Parse(value);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public static readonly StatusValueObject Locked =
        new(StatusType.Locked);

    public static readonly StatusValueObject Pending =
        new(StatusType.Pending);

    public static readonly StatusValueObject Active =
        new(StatusType.Active);
}