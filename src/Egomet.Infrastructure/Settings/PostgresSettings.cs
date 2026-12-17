
using System;
using Npgsql;

namespace Egomet.Infrastructure.Settings;

/// <summary>
/// Defines PostgreSQL connection settings and provides
/// a method for building the database connection string.
/// </summary>
public sealed class PostgresSettings
{
    public required string Host { get; init; }
    public required int Port { get; init; }
    public required string Username { get; init; }
    public required string Password { get; init; }
    public required string Database { get; init; }

    public string ToConnectionString()
        => new NpgsqlConnectionStringBuilder
        {
            Host = Host,
            Port = Port,
            Username = Username,
            Password = Password,
            Database = Database
        }.ConnectionString;
}