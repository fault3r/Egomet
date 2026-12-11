
using System;
using Egomet.Core.Abstraction;
using Egomet.Core.Exceptions;

namespace Egomet.Core.ValueObjects;

/// <summary>
/// Represents a validated, non-empty GUID-based identity.
/// </summary>
public sealed class IdentityValueObject
    : ValueObject<IdentityValueObject>
{
    public Guid Value { get; }

    private IdentityValueObject(Guid value)
    {
        if (!IsValid(value))
            throw new DomainException("Invalid identity.");

        Value = value;
    }

    private IdentityValueObject(string value)
    {
        if (!TryValidate(value, out var validated))
            throw new DomainException("Invalid identity.");

        Value = validated;
    }

    private static bool IsValid(Guid value)
    {
        if (value == Guid.Empty)
            return false;

        return true;
    }


    private static bool TryValidate(
        string? value,
        out Guid validated)
    {
        validated = Guid.Empty;

        if (string.IsNullOrWhiteSpace(value))
            return false;

        if (!Guid.TryParse(value.Trim(), out var guid))
            return false;

        if (!IsValid(guid))
            return false;

        validated = guid;

        return true;
    }

    public static IdentityValueObject From(Guid guid)
        => new(guid);

    public static IdentityValueObject Parse(string value)
        => new(value);

    public static IdentityValueObject New()
        => new(Guid.NewGuid());

    public static bool TryParse(
        string? value,
        out IdentityValueObject? identity)
    {
        identity = null;

        if (!TryValidate(value, out _))
            return false;

        identity = new(value!);

        return true;
    }

    public override string ToString()
        => Value.ToString();

    public static implicit operator string(
        IdentityValueObject identity)
        => identity.ToString();

    public static explicit operator IdentityValueObject(
        string value)
        => Parse(value);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}