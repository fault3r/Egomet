
using System;
using Egomet.Core.Abstraction;
using Egomet.Core.Exceptions;

namespace Egomet.Core.ValueObjects;

/// <summary>
/// Represents a validated email address with normalized formatting.
/// </summary>
public sealed class EmailValueObject
    : ValueObject<EmailValueObject>
{
    public string Value { get; }

    public const int MaxLength = 254;

    private EmailValueObject(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (!TryValidate(value, out var validated))
            throw new DomainException("Invalid email address.");

        Value = validated;
    }

    private static bool TryValidate(
        string? value,
        out string validated)
    {
        validated = string.Empty;

        if (string.IsNullOrWhiteSpace(value))
            return false;

        value = value.Trim();

        if (value.Length > MaxLength)
            return false;

        var atIndex = value.IndexOf('@');

        if (atIndex <= 0 ||
            atIndex != value.LastIndexOf('@'))
            return false;

        var domain = value[(atIndex + 1)..];

        if (domain.Length == 0 ||
            domain.StartsWith('.') ||
            domain.EndsWith('.') ||
            domain.Contains("..") ||
            !domain.Contains('.'))
            return false;

        validated = value.ToLowerInvariant();

        return true;
    }

    public static EmailValueObject Parse(string value)
        => new(value);

    public static bool TryParse(
        string? value,
        out EmailValueObject? email)
    {
        email = null;

        if (!TryValidate(value, out var validated))
            return false;

        email = new(validated);

        return true;
    }

    public override string ToString()
        => Value;

    public static implicit operator string(
        EmailValueObject email)
        => email.Value;

    public static explicit operator EmailValueObject(
        string value)
        => Parse(value);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
