using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace RiversideGym.IntegrationTests;

/// <summary>Proves the modern app's migrations stay out of the legacy schema.</summary>
public sealed class SharedDatabaseTests(SqlServerFixture database)
{
    [Fact]
    public async Task Migrations_create_tables_only_in_the_app_schema()
    {
        var tables = await QueryTablesAsync();

        Assert.Equal(["Bookings", "Classes", "Members"], tables.Where(t => t.Schema == "dbo").Select(t => t.Name).Order());
        Assert.Equal(["AuditEntries", "ModuleCutover", "__EFMigrationsHistory"], tables.Where(t => t.Schema == "app").Select(t => t.Name).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task The_model_has_no_changes_missing_from_the_migrations()
    {
        await using var db = database.CreateDbContext();

        Assert.False(db.Database.HasPendingModelChanges(), "Run `dotnet ef migrations add` for the latest model changes.");
        Assert.Empty(await db.Database.GetPendingMigrationsAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Every_module_is_seeded_on_legacy()
    {
        await using var connection = await database.OpenConnectionAsync();
        await using var command = new SqlCommand("SELECT ModuleKey, Target FROM app.ModuleCutover ORDER BY ModuleKey", connection);
        await using var reader = await command.ExecuteReaderAsync(TestContext.Current.CancellationToken);

        var rows = new List<(string, string)>();
        while (await reader.ReadAsync(TestContext.Current.CancellationToken))
        {
            rows.Add((reader.GetString(0), reader.GetString(1)));
        }

        // The legacy app reads exactly these strings (Data/ModuleRouting.cs), so they are part of the contract.
        Assert.Equal([("classes", "Legacy"), ("members", "Legacy")], rows);
    }

    private async Task<List<(string Schema, string Name)>> QueryTablesAsync()
    {
        await using var connection = await database.OpenConnectionAsync();
        await using var command = new SqlCommand("SELECT TABLE_SCHEMA, TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'", connection);
        await using var reader = await command.ExecuteReaderAsync(TestContext.Current.CancellationToken);

        var tables = new List<(string, string)>();
        while (await reader.ReadAsync(TestContext.Current.CancellationToken))
        {
            tables.Add((reader.GetString(0), reader.GetString(1)));
        }

        return tables;
    }
}
