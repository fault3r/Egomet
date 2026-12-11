
using System;
using Egomet.Core.Abstraction;
using Egomet.Core.Exceptions;

namespace Egomet.Core.ValueObjects;

/// <summary>
/// Represents a validated password hash.
/// </summary>
public sealed class PasswordHashValueObject
    : ValueObject<PasswordHashValueObject>
{
    public string Value { get; }

    public const int MaxLength = 4096;

    private PasswordHashValueObject(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (!TryValidate(value, out var validated))
            throw new DomainException("Invalid password hash.");

        Value = validated;
    }

    private static bool TryValidate(
        string? value,
        out string validated)
    {
        validated = string.Empty;

        if (string.IsNullOrWhiteSpace(value) ||
            value.Length > MaxLength)
            return false;

        validated = value;

        return true;
    }

    public static PasswordHashValueObject Parse(string value)
        => new(value);

    public static bool TryParse(
        string? value,
        out PasswordHashValueObject? hash)
    {
        hash = null;

        if (!TryValidate(value, out var validated))
            return false;

        hash = new(validated);

        return true;
    }

    public override string ToString()
        => Value;

    public static implicit operator string(
        PasswordHashValueObject hash)
        => hash.Value;

    public static explicit operator PasswordHashValueObject(
        string value)
        => Parse(value);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}