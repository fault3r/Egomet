
using System;
using Egomet.Core.Abstraction;
using Egomet.Core.Exceptions;

namespace Egomet.Core.ValueObjects;

/// <summary>
/// Represents a validated user role with predefined role values.
/// </summary>
public sealed class RoleValueObject
    : ValueObject<RoleValueObject>
{
    public enum RoleType
    {
        User = 1,
        Admin = 101
    }

    public RoleType Value { get; }

    private RoleValueObject(RoleType value)
    {
        if (!IsValid(value))
            throw new DomainException("Invalid role.");

        Value = value;
    }

    private RoleValueObject(string value)
    {
        if (!TryValidate(value, out var validated))
            throw new DomainException("Invalid role.");

        Value = validated;
    }

    private static bool IsValid(RoleType value)
    {
        return value is (
            RoleType.Admin or
            RoleType.User
        );
    }

    private static bool TryValidate(
        string? value,
        out RoleType validated)
    {
        validated = default;

        if (string.IsNullOrWhiteSpace(value))
            return false;

        if (!Enum.TryParse(
                value: value.Trim(),
                ignoreCase: true,
                result: out RoleType roleType
            ))
            return false;

        if (!IsValid(roleType))
            return false;

        validated = roleType;

        return true;
    }

    public static RoleValueObject From(RoleType roleType)
        => new(roleType);

    public static RoleValueObject Parse(string value)
        => new(value);

    public static bool TryParse(
        string? value,
        out RoleValueObject? role)
    {
        role = null;

        if (!TryValidate(value, out var validated))
            return false;

        role = new(validated);

        return true;
    }

    public bool IsUser => Value == RoleType.User;

    public bool IsAdmin => Value == RoleType.Admin;

    public override string ToString()
        => Value.ToString().ToLowerInvariant();

    public static implicit operator string(RoleValueObject role)
        => role.ToString();

    public static explicit operator RoleValueObject(string value)
        => Parse(value);

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public static readonly RoleValueObject Admin =
        new(RoleType.Admin);

    public static readonly RoleValueObject User =
        new(RoleType.User);
}