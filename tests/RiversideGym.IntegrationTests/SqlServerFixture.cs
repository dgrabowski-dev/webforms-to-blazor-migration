using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RiversideGym.Infrastructure;
using RiversideGym.Infrastructure.Persistence;
using Testcontainers.MsSql;

[assembly: AssemblyFixture(typeof(RiversideGym.IntegrationTests.SqlServerFixture))]

// The tests share one database, and the parity tests compare two reads of the same table, so run them one at a time.
[assembly: Xunit.v3.Parallelization(Mode = Xunit.Sdk.ParallelMode.None)]

namespace RiversideGym.IntegrationTests;

/// <summary>
/// One SQL Server container for the whole test run, built the way production was:
/// first the legacy SQL scripts, then the modern app's EF Core migrations on top.
/// </summary>
public sealed partial class SqlServerFixture : IAsyncLifetime
{
    private readonly MsSqlContainer container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    public string ConnectionString { get; private set; } = "";

    public async ValueTask InitializeAsync()
    {
        await container.StartAsync();

        var scripts = Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "legacy-sql"), "*.sql").Order(StringComparer.Ordinal).ToList();
        await RunScriptAsync(container.GetConnectionString(), scripts[0]); // 00_create_database.sql, against master

        ConnectionString = new SqlConnectionStringBuilder(container.GetConnectionString()) { InitialCatalog = "RiversideGym" }.ConnectionString;
        foreach (var script in scripts.Skip(1))
        {
            await RunScriptAsync(ConnectionString, script);
        }

        await using var db = CreateDbContext();
        await db.Database.MigrateAsync();
    }

    public GymDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<GymDbContext>();
        DependencyInjection.ConfigureSqlServer(options, ConnectionString);
        return new GymDbContext(options.Options);
    }

    public IDbContextFactory<GymDbContext> CreateDbContextFactory() => new Factory(this);

    public async Task<SqlConnection> OpenConnectionAsync()
    {
        var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        return connection;
    }

    public ValueTask DisposeAsync() => container.DisposeAsync();

    private static async Task RunScriptAsync(string connectionString, string path)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        // sqlcmd batch separator: GO on a line of its own.
        foreach (var batch in GoSeparator().Split(await File.ReadAllTextAsync(path)).Where(b => !string.IsNullOrWhiteSpace(b)))
        {
            await using var command = new SqlCommand(batch, connection);
            await command.ExecuteNonQueryAsync();
        }
    }

    [GeneratedRegex(@"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)]
    private static partial Regex GoSeparator();

    private sealed class Factory(SqlServerFixture fixture) : IDbContextFactory<GymDbContext>
    {
        public GymDbContext CreateDbContext() => fixture.CreateDbContext();
    }
}
