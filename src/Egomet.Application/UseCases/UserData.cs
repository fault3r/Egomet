namespace Egomet.Application.UseCases;

public sealed record UserData(
    string Id,
    string Email,
    string FullName,
    string Role,
    string Status);
