
using System;
using System.Text.RegularExpressions;
using Egomet.Core.Abstraction;

namespace Egomet.Core.ValueObjects;

public sealed class EmailValueObject
    : ValueObject<EmailValueObject>
{
    public string Value { get; }

    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.CultureInvariant |
        RegexOptions.Compiled,
        TimeSpan.FromMilliseconds(250)
    );

    private EmailValueObject(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        value = value.Trim();

        if (!IsValid(value))
            throw new FormatException(
                "Invalid email address.");

        Value = Normalize(value);
    }

    private static bool IsValid(string value)
    {
        if (value.Length > 254)
            return false;

        var atIndex = value.IndexOf('@');

        if (atIndex <= 0 || atIndex > 64)
            return false;

        var local = value[..atIndex];
        var domain = value[(atIndex + 1)..];

        if (local.StartsWith(".", StringComparison.Ordinal)
            || local.EndsWith(".", StringComparison.Ordinal)
            || local.Contains("..", StringComparison.Ordinal))
            return false;

        if (domain.StartsWith(".", StringComparison.Ordinal)
            || domain.EndsWith(".", StringComparison.Ordinal)
            || domain.Contains("..", StringComparison.Ordinal))
            return false;

        return EmailRegex.IsMatch(value);
    }

    private static string Normalize(string value)
    {
        return value.ToLowerInvariant();
    }

    public static EmailValueObject Parse(string value)
    {
        return new(value);
    }

    public static bool TryParse(
        string? value,
        out EmailValueObject? email)
    {
        email = null;

        if (string.IsNullOrWhiteSpace(value))
            return false;

        try
        {
            email = Parse(value);
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
        catch (FormatException)
        {
            return false;
        }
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
