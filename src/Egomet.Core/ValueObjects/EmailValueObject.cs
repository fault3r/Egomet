
using System;
using System.Collections.Generic;
using System.Globalization;
using Egomet.Core.Abstraction;

namespace Egomet.Core.ValueObjects;

public sealed class EmailValueObject
    : ValueObject<EmailValueObject>
{
    public string Value { get; }

    private const int MaxLength = 254;
    private const int MaxLocalLength = 64;
    private const int MaxDomainLength = 253;
    private const int MaxLabelLength = 63;

    private EmailValueObject(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        value = value.Trim();

        if (!TryNormalize(value, out var normalized))
            throw new FormatException("Invalid email address.");

        Value = normalized;
    }

    private static bool TryNormalize(
        string value,
        out string normalized)
    {
        normalized = string.Empty;

        if (string.IsNullOrWhiteSpace(value))
            return false;

        var atIndex = value.IndexOf('@');

        if (atIndex <= 0 
            || atIndex != value.LastIndexOf('@'))
            return false;

        var local = value[..atIndex];
        var domain = value[(atIndex + 1)..];

        // Validate local part.
        if (local.Length is 0 or > MaxLocalLength)
            return false;

        if (local.StartsWith(".", StringComparison.Ordinal)
            || local.EndsWith(".", StringComparison.Ordinal)
            || local.Contains("..", StringComparison.Ordinal))
            return false;

        foreach (var character in local)
        {
            if (char.IsAsciiLetterOrDigit(character))
                continue;

            if ("!#$%&'*+-/=?^_`{|}~.".Contains(character))
                continue;

            return false;
        }

        // Normalize and validate domain.
        if (string.IsNullOrWhiteSpace(domain))
            return false;

        string asciiDomain;

        try
        {
            var idn = new IdnMapping
            {
                UseStd3AsciiRules = true
            };

            asciiDomain = idn.GetAscii(domain)
                .ToLowerInvariant();
        }
        catch (ArgumentException)
        {
            return false;
        }

        if (asciiDomain.Length > MaxDomainLength)
            return false;

        var labels = asciiDomain.Split('.');

        if (labels.Length < 2)
            return false;

        foreach (var label in labels)
        {
            if (label.Length is 0 or > MaxLabelLength)
                return false;

            if (label.StartsWith("-", StringComparison.Ordinal)
                || label.EndsWith("-", StringComparison.Ordinal))
                return false;
        }

        // Normalize the complete email address.
        var result = $"{local.ToLowerInvariant()}@{asciiDomain}";

        if (result.Length > MaxLength)
            return false;

        normalized = result;

        return true;
    }

    public static EmailValueObject Parse(string value)
        => new(value);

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
        catch (FormatException)
        {
            return false;
        }
        catch (ArgumentException)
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
