using RiversideGym.Core.Members;

namespace RiversideGym.Core.Tests;

public sealed class MemberServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 18, 9, 30, 0, TimeSpan.Zero);

    private readonly InMemoryMemberStore store = new();
    private readonly RecordingAuditLog audit = new();
    private readonly MemberService service;

    public MemberServiceTests() => service = new MemberService(store, audit, new TestUser(), new FixedClock(Now));

    private static MemberInput ValidInput(string email = "new.member@example.com") =>
        new("Fiona", "MacLeod", email, null, MembershipType.Standard, IsActive: true);

    [Fact]
    public async Task Add_trims_names_and_lower_cases_email()
    {
        var result = await service.AddAsync(
            ValidInput() with { FirstName = "  Fiona ", Email = "  Fiona.MacLeod@Example.COM " },
            TestContext.Current.CancellationToken);

        Assert.True(result.Succeeded);
        Assert.Equal("Fiona", result.Value!.FirstName);
        Assert.Equal("fiona.macleod@example.com", result.Value.Email);
    }

    [Fact]
    public async Task Add_sets_joined_date_from_the_clock()
    {
        var result = await service.AddAsync(ValidInput(), TestContext.Current.CancellationToken);

        Assert.Equal(Now.DateTime, result.Value!.JoinedOn);
    }

    [Fact]
    public async Task Add_stores_blank_phone_as_null()
    {
        var result = await service.AddAsync(ValidInput() with { Phone = "   " }, TestContext.Current.CancellationToken);

        Assert.Null(result.Value!.Phone);
    }

    [Theory]
    [InlineData("", "MacLeod", "a@example.com")]
    [InlineData("Fiona", "   ", "a@example.com")]
    [InlineData("Fiona", "MacLeod", "not-an-email")]
    [InlineData("Fiona", "MacLeod", "")]
    public async Task Add_rejects_invalid_input(string firstName, string lastName, string email)
    {
        var result = await service.AddAsync(
            ValidInput() with { FirstName = firstName, LastName = lastName, Email = email },
            TestContext.Current.CancellationToken);

        Assert.False(result.Succeeded);
        Assert.Empty(store.All);
        Assert.Empty(audit.Entries);
    }

    [Fact]
    public async Task Add_rejects_an_email_another_member_uses_ignoring_case()
    {
        store.Seed("Aisha", "Khan", "aisha.khan@example.com");

        var result = await service.AddAsync(ValidInput("Aisha.Khan@example.com"), TestContext.Current.CancellationToken);

        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, e => e.Contains("already uses", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Add_writes_an_audit_entry()
    {
        var result = await service.AddAsync(ValidInput(), TestContext.Current.CancellationToken);

        var entry = Assert.Single(audit.Entries);
        Assert.Equal("Created", entry.Action);
        Assert.Equal(result.Value!.MemberId.ToString(System.Globalization.CultureInfo.InvariantCulture), entry.EntityId);
        Assert.Equal("test.user", entry.ChangedBy);
        Assert.Equal(Now, entry.ChangedAtUtc);
    }

    [Fact]
    public async Task Update_keeps_own_email_without_a_duplicate_error()
    {
        var existing = store.Seed("Aisha", "Khan", "aisha.khan@example.com");

        var result = await service.UpdateAsync(
            existing.MemberId,
            new MemberInput("Aisha", "Khan-Smith", "aisha.khan@example.com", null, MembershipType.Premium, true),
            TestContext.Current.CancellationToken);

        Assert.True(result.Succeeded);
        Assert.Equal("Khan-Smith", (await store.FindAsync(existing.MemberId, TestContext.Current.CancellationToken))!.LastName);
    }

    [Fact]
    public async Task Update_records_only_the_fields_that_changed()
    {
        var existing = store.Seed("Aisha", "Khan", "aisha.khan@example.com");

        await service.UpdateAsync(
            existing.MemberId,
            new MemberInput("Aisha", "Khan", "aisha.k@example.com", null, MembershipType.Standard, true),
            TestContext.Current.CancellationToken);

        var entry = Assert.Single(audit.Entries);
        Assert.Equal("Email: 'aisha.khan@example.com' -> 'aisha.k@example.com'", entry.Changes);
    }

    [Fact]
    public async Task Update_with_no_changes_writes_nothing()
    {
        var existing = store.Seed("Aisha", "Khan", "aisha.khan@example.com");

        var result = await service.UpdateAsync(
            existing.MemberId,
            new MemberInput("Aisha", "Khan", "aisha.khan@example.com", null, MembershipType.Standard, true),
            TestContext.Current.CancellationToken);

        Assert.True(result.Succeeded);
        Assert.Empty(audit.Entries);
    }

    [Fact]
    public async Task Update_of_a_missing_member_fails()
    {
        var result = await service.UpdateAsync(999, ValidInput(), TestContext.Current.CancellationToken);

        Assert.False(result.Succeeded);
    }

    [Fact]
    public async Task Search_treats_blank_term_as_no_filter()
    {
        store.Seed("Aisha", "Khan", "aisha.khan@example.com");
        store.Seed("Callum", "Fraser", "callum.fraser@example.com");

        var results = await service.SearchAsync("   ", TestContext.Current.CancellationToken);

        Assert.Equal(2, results.Count);
    }
}
