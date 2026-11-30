
using System;
using System.Collections.Generic;
using Egomet.Core.Abstraction;

namespace Egomet.Core.ValueObjects;

public sealed class FullNameValueObject
    : ValueObject<FullNameValueObject>
{
    public string FirstName { get; }
    public string LastName { get; }

    private const int MinLength = 5;
    private const int MaxLength = 100;

    private FullNameValueObject(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (!TryNormalize(value, out var firstName, out var lastName))
            throw new FormatException("Invalid full name.");

        FirstName = firstName;
        LastName = lastName;
    }

    private FullNameValueObject(
        string firstName,
        string lastName)
    {
        ArgumentNullException.ThrowIfNull(firstName);
        ArgumentNullException.ThrowIfNull(lastName);

        if (!TryNormalize(
            firstName,
            lastName,
            out var normalizedFirstName,
            out var normalizedLastName))
            throw new FormatException("Invalid full name.");

        FirstName = normalizedFirstName;
        LastName = normalizedLastName;
    }

    private static bool TryNormalize(
        string value,
        out string firstName,
        out string lastName)
    {
        firstName = string.Empty;
        lastName = string.Empty;

        if (string.IsNullOrWhiteSpace(value))
            return false;

        var parts = value.Split(
            (char[]?)null,
            StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length < 2)
            return false;

        firstName = parts[0];
        lastName = string.Join(' ', parts[1..]);

        var fullName = $"{firstName} {lastName}";

        if (fullName.Length is < MinLength or > MaxLength)
        {
            firstName = string.Empty;
            lastName = string.Empty;

            return false;
        }

        return true;
    }

    private static bool TryNormalize(
        string firstName,
        string lastName,
        out string normalizedFirstName,
        out string normalizedLastName)
    {
        normalizedFirstName = string.Empty;
        normalizedLastName = string.Empty;

        if (string.IsNullOrWhiteSpace(firstName)
            || string.IsNullOrWhiteSpace(lastName))
            return false;

        normalizedFirstName = string.Join(
            ' ',
            firstName.Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries));

        normalizedLastName = string.Join(
            ' ',
            lastName.Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries));

        var fullName = $"{normalizedFirstName} {normalizedLastName}";

        if (fullName.Length is < MinLength or > MaxLength)
        {
            normalizedFirstName = string.Empty;
            normalizedLastName = string.Empty;

            return false;
        }

        return true;
    }

    public static FullNameValueObject From(
        string firstName,
        string lastName)
        => new(firstName, lastName);

    public static FullNameValueObject Parse(string value)
        => new(value);

    public static bool TryParse(
        string? value,
        out FullNameValueObject? fullName)
    {
        fullName = null;

        if (string.IsNullOrWhiteSpace(value))
            return false;

        try
        {
            fullName = Parse(value);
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
        => $"{FirstName} {LastName}";

    public static implicit operator string(
        FullNameValueObject fullName)
        => fullName.ToString();

    public static explicit operator FullNameValueObject(
        string value)
        => Parse(value);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return FirstName;
        yield return LastName;
    }

    #region EF Core

    private FullNameValueObject()
    {
        FirstName = null!;
        LastName = null!;
    }

    #endregion
}
