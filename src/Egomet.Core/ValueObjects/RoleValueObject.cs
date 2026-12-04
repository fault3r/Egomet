
using System;
using Egomet.Core.Abstraction;
using Egomet.Core.Exceptions;

namespace Egomet.Core.ValueObjects;

public sealed class RoleValueObject
    : ValueObject<RoleValueObject>
{
    public enum RoleType
    {
        Unsupported = 0,
        User = 1,
        Admin = 101
    }

    public RoleType Value { get; }

    private RoleValueObject(RoleType value)
    {
        if (value is not (RoleType.User or RoleType.Admin))
            throw new DomainException("Invalid role.");

        Value = value;
    }

    private RoleValueObject(string value)
    {
        if (!TryValidate(value, out var validated))
            throw new DomainException("Invalid role.");

        Value = validated;
    }

    private static bool TryValidate(
        string? value,
        out RoleType validated)
    {
        validated = RoleType.Unsupported;

        if (string.IsNullOrWhiteSpace(value))
            return false;

        if (!Enum.TryParse(
                value.Trim(),
                ignoreCase: true,
                out RoleType roleType
            ))
            return false;

        if (roleType is not (RoleType.User or RoleType.Admin))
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