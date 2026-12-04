
using System;
using Egomet.Core.Abstraction;
using Egomet.Core.Exceptions;

namespace Egomet.Core.ValueObjects;

public sealed class StatusValueObject
    : ValueObject<StatusValueObject>
{
    public enum StatusType
    {
        Unsupported = 0,
        Locked = 1,
        Pending = 2,
        Active = 3
    }

    public StatusType Value { get; }

    private StatusValueObject(StatusType value)
    {
        if (value is not (
            StatusType.Locked or
            StatusType.Pending or
            StatusType.Active))
            throw new DomainException("Invalid status.");

        Value = value;
    }

    private StatusValueObject(string value)
    {
        if (!TryValidate(value, out var validated))
            throw new DomainException("Invalid status.");

        Value = validated;
    }

    private static bool TryValidate(
        string? value,
        out StatusType validated)
    {
        validated = StatusType.Unsupported;

        if (string.IsNullOrWhiteSpace(value))
            return false;

        if (!Enum.TryParse(
                value.Trim(),
                ignoreCase: true,
                out StatusType statusType
            ))
            return false;

        if (statusType is not (
            StatusType.Locked or
            StatusType.Pending or
            StatusType.Active))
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