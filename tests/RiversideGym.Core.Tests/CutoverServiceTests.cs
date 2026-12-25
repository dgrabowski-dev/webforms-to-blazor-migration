using RiversideGym.Core.Cutover;

namespace RiversideGym.Core.Tests;

public sealed class CutoverServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 18, 9, 30, 0, TimeSpan.Zero);

    private readonly InMemoryCutoverStore store = new();
    private readonly RecordingAuditLog audit = new();
    private readonly CutoverService service;

    public CutoverServiceTests() => service = new CutoverService(store, audit, new TestUser(), new FixedClock(Now));

    [Fact]
    public async Task Every_module_starts_on_legacy()
    {
        var all = await service.GetAllAsync(TestContext.Current.CancellationToken);

        Assert.All(all, c => Assert.Equal(CutoverTarget.Legacy, c.Target));
    }

    [Fact]
    public async Task Switching_an_implemented_module_to_modern_records_who_and_when()
    {
        var result = await service.SwitchAsync(AppModule.Members, CutoverTarget.Modern, TestContext.Current.CancellationToken);

        Assert.True(result.Succeeded);
        Assert.True(await service.IsOnModernAsync(AppModule.Members, TestContext.Current.CancellationToken));
        var entry = Assert.Single(audit.Entries);
        Assert.Equal("Target: 'Legacy' -> 'Modern'", entry.Changes);
        Assert.Equal("test.user", entry.ChangedBy);
        Assert.Equal(Now, entry.ChangedAtUtc);
    }

    [Fact]
    public async Task A_module_not_built_yet_cannot_move_to_modern()
    {
        var result = await service.SwitchAsync(AppModule.Classes, CutoverTarget.Modern, TestContext.Current.CancellationToken);

        Assert.False(result.Succeeded);
        Assert.False(await service.IsOnModernAsync(AppModule.Classes, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Rolling_back_returns_the_module_to_legacy()
    {
        var ct = TestContext.Current.CancellationToken;
        await service.SwitchAsync(AppModule.Members, CutoverTarget.Modern, ct);

        var result = await service.SwitchAsync(AppModule.Members, CutoverTarget.Legacy, ct);

        Assert.True(result.Succeeded);
        Assert.False(await service.IsOnModernAsync(AppModule.Members, ct));
        Assert.Equal(2, audit.Entries.Count);
    }

    [Fact]
    public async Task Switching_to_the_current_target_does_nothing()
    {
        var result = await service.SwitchAsync(AppModule.Members, CutoverTarget.Legacy, TestContext.Current.CancellationToken);

        Assert.True(result.Succeeded);
        Assert.Empty(audit.Entries);
    }

    [Fact]
    public async Task Unknown_module_is_rejected()
    {
        var result = await service.SwitchAsync("payroll", CutoverTarget.Modern, TestContext.Current.CancellationToken);

        Assert.False(result.Succeeded);
    }
}
