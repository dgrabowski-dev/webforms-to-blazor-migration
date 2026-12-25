using System.Data;
using Microsoft.Data.SqlClient;
using RiversideGym.Core.Members;
using RiversideGym.Infrastructure.Stores;

namespace RiversideGym.IntegrationTests;

/// <summary>
/// Characterisation tests: the modern code must read and write dbo.Members exactly as the legacy
/// stored procedures do, because both apps use the table at the same time during the migration.
/// </summary>
public sealed class LegacyParityTests(SqlServerFixture database)
{
    private readonly EfMemberStore store = new(database.CreateDbContextFactory());

    [Theory]
    [InlineData(null)]
    [InlineData("wilson")]
    [InlineData("ia")]
    [InlineData("@example.com")]
    [InlineData("no-such-member")]
    public async Task Search_returns_the_same_members_in_the_same_order_as_the_legacy_procedure(string? term)
    {
        var legacyIds = new List<int>();
        await using (var connection = await database.OpenConnectionAsync())
        await using (var command = new SqlCommand("dbo.usp_Member_Search", connection) { CommandType = CommandType.StoredProcedure })
        {
            command.Parameters.Add(new SqlParameter("@Term", SqlDbType.NVarChar, 100) { Value = (object?)term ?? DBNull.Value });
            await using var reader = await command.ExecuteReaderAsync(TestContext.Current.CancellationToken);
            while (await reader.ReadAsync(TestContext.Current.CancellationToken))
            {
                legacyIds.Add(reader.GetInt32(0));
            }
        }

        var modern = await store.SearchAsync(term, TestContext.Current.CancellationToken);

        Assert.Equal(legacyIds, modern.Select(m => m.MemberId));
    }

    [Fact]
    public async Task A_member_saved_by_the_modern_app_reads_back_correctly_through_the_legacy_procedure()
    {
        var saved = await store.AddAsync(
            new Member
            {
                FirstName = "Isla",
                LastName = "Grant",
                Email = $"isla.grant.{Guid.NewGuid():N}@example.com",
                Phone = "07700 900200",
                MembershipType = MembershipType.Student,
                JoinedOn = new DateTime(2026, 12, 18, 10, 0, 0),
                IsActive = true,
            },
            TestContext.Current.CancellationToken);

        await using var connection = await database.OpenConnectionAsync();
        await using var command = new SqlCommand("dbo.usp_Member_Get", connection) { CommandType = CommandType.StoredProcedure };
        command.Parameters.AddWithValue("@MemberId", saved.MemberId);
        await using var reader = await command.ExecuteReaderAsync(TestContext.Current.CancellationToken);

        Assert.True(await reader.ReadAsync(TestContext.Current.CancellationToken));
        Assert.Equal("Isla", reader["FirstName"]);
        Assert.Equal(saved.Email, reader["Email"]);
        Assert.Equal("Student", reader["MembershipType"]); // the legacy dropdown's exact value
        Assert.Equal(new DateTime(2026, 12, 18, 10, 0, 0), reader["JoinedOn"]);
    }

    [Fact]
    public async Task A_member_saved_by_the_legacy_procedure_reads_correctly_in_the_modern_app()
    {
        int memberId;
        await using (var connection = await database.OpenConnectionAsync())
        await using (var command = new SqlCommand("dbo.usp_Member_Save", connection) { CommandType = CommandType.StoredProcedure })
        {
            command.Parameters.AddWithValue("@FirstName", "Hamish");
            command.Parameters.AddWithValue("@LastName", "Stewart");
            command.Parameters.AddWithValue("@Email", $"hamish.{Guid.NewGuid():N}@example.com");
            command.Parameters.AddWithValue("@Phone", DBNull.Value);
            command.Parameters.AddWithValue("@MembershipType", "Premium");
            command.Parameters.AddWithValue("@IsActive", false);
            memberId = (int)(await command.ExecuteScalarAsync(TestContext.Current.CancellationToken))!;
        }

        var member = await store.FindAsync(memberId, TestContext.Current.CancellationToken);

        Assert.NotNull(member);
        Assert.Equal(MembershipType.Premium, member.MembershipType);
        Assert.Null(member.Phone);
        Assert.False(member.IsActive);
    }
}
