
using System;
using Egomet.Core.Abstraction;
using Egomet.Core.Exceptions;

namespace Egomet.Core.ValueObjects;

/// <summary>
/// Represents a validated full name consisting of first and last names.
/// </summary>
public sealed class FullNameValueObject
    : ValueObject<FullNameValueObject>
{
    public string FirstName { get; }
    public string LastName { get; }

    public const int MinLength = 5;
    public const int MaxLength = 100;

    private FullNameValueObject(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (!TryValidate(value, out var firstName, out var lastName))
            throw new DomainException("Invalid full name.");

        FirstName = firstName;
        LastName = lastName;
    }

    private static bool TryValidate(
        string? value,
        out string firstName,
        out string lastName)
    {
        firstName = string.Empty;
        lastName = string.Empty;

        if (string.IsNullOrWhiteSpace(value))
            return false;

        var parts = value.Split(
            (char[]?)null,
            StringSplitOptions.RemoveEmptyEntries
        );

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

    public static FullNameValueObject Parse(string value)
        => new(value);

    public static bool TryParse(
        string? value,
        out FullNameValueObject? fullName)
    {
        fullName = null;

        if (!TryValidate(value, out _, out _))
            return false;

        fullName = new(value!);

        return true;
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

    #region ⤚EFCore
    private FullNameValueObject()
    {
        FirstName = null!;
        LastName = null!;
    }
    #endregion
}