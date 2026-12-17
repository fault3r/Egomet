using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Egomet.Infrastructure.Persistence.Contexts;

public sealed class PostgresDbContextFactory
    : IDesignTimeDbContextFactory<PostgresDbContext>
{
    public PostgresDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("EGOMET_CONNECTION_STRING")
            ?? "Host=localhost;Port=5432;Database=EgometDb;Username=Egomet";

        var options = new DbContextOptionsBuilder<PostgresDbContext>()
            .UseNpgsql(
                connectionString,
                postgres => postgres.MigrationsAssembly(
                    typeof(PostgresDbContext).Assembly.FullName))
            .Options;

        return new PostgresDbContext(options);
    }
}
