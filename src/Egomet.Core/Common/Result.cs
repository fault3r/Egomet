
using System;

namespace Egomet.Core.Common;

/// <summary>
/// Represents the outcome of an operation, indicating success or failure.
/// </summary>
public readonly struct Result
{
    public bool IsSuccess { get; init; }
    public string? Error { get; init; }

    private Result(bool isSuccess, string? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsFailure => !IsSuccess;

    public static Result Success()
    {
        return new(true, null);
    }

    public static Result Failure(string error)
    {
        ArgumentException.ThrowIfNullOrEmpty(error);

        return new(false, error);
    }
}

/// <summary>
/// Represents the outcome of an operation, containing a value on success
/// or an error message on failure.
/// </summary>
/// 
/// <typeparam name="T">
/// The type of the result value.
/// </typeparam>
public readonly struct Result<T>
    where T : class
{
    public bool IsSuccess { get; init; }
    public string? Error { get; init; }
    public T? Value { get; init; }

    private Result(
        bool isSuccess,
        string? error,
        T? value)
    {
        IsSuccess = isSuccess;
        Error = error;
        Value = value;
    }

    public bool IsFailure => !IsSuccess;

    public static Result<T> Success(T value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return new(true, null, value);
    }

    public static Result<T> Failure(string error)
    {
        ArgumentException.ThrowIfNullOrEmpty(error);

        return new(false, error, null);
    }
}