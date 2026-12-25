using RiversideGym.Core.Auditing;
using RiversideGym.Core.Common;
using RiversideGym.Core.Cutover;
using RiversideGym.Core.Members;

namespace RiversideGym.Core.Tests;

internal sealed class InMemoryMemberStore : IMemberStore
{
    private readonly List<Member> members = [];
    private int nextId = 1;

    public IReadOnlyList<Member> All => members;

    public Member Seed(string firstName, string lastName, string email)
    {
        var member = new Member { MemberId = nextId++, FirstName = firstName, LastName = lastName, Email = email };
        members.Add(member);
        return Copy(member);
    }

    public Task<IReadOnlyList<Member>> SearchAsync(string? term, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<Member>>(members
            .Where(m => term is null || m.FirstName.Contains(term, StringComparison.OrdinalIgnoreCase)
                || m.LastName.Contains(term, StringComparison.OrdinalIgnoreCase)
                || m.Email.Contains(term, StringComparison.OrdinalIgnoreCase))
            .Select(Copy).ToList());

    public Task<Member?> FindAsync(int memberId, CancellationToken cancellationToken) =>
        Task.FromResult(members.Where(m => m.MemberId == memberId).Select(Copy).SingleOrDefault());

    public Task<bool> EmailInUseAsync(string email, int? exceptMemberId, CancellationToken cancellationToken) =>
        Task.FromResult(members.Any(m => m.Email == email && m.MemberId != exceptMemberId));

    public Task<Member> AddAsync(Member member, CancellationToken cancellationToken)
    {
        member.MemberId = nextId++;
        members.Add(Copy(member));
        return Task.FromResult(member);
    }

    public Task UpdateAsync(Member member, CancellationToken cancellationToken)
    {
        members[members.FindIndex(m => m.MemberId == member.MemberId)] = Copy(member);
        return Task.CompletedTask;
    }

    // Copies so tests can't pass by accidentally sharing an instance with the "database".
    private static Member Copy(Member m) => new()
    {
        MemberId = m.MemberId,
        FirstName = m.FirstName,
        LastName = m.LastName,
        Email = m.Email,
        Phone = m.Phone,
        MembershipType = m.MembershipType,
        JoinedOn = m.JoinedOn,
        IsActive = m.IsActive,
    };
}

internal sealed class InMemoryCutoverStore : ICutoverStore
{
    private readonly List<ModuleCutover> cutovers = AppModule.All
        .Select(key => new ModuleCutover { ModuleKey = key, Target = CutoverTarget.Legacy, ChangedBy = "seed" })
        .ToList();

    public Task<IReadOnlyList<ModuleCutover>> GetAllAsync(CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<ModuleCutover>>(cutovers
            .Select(c => new ModuleCutover { ModuleKey = c.ModuleKey, Target = c.Target, ChangedAtUtc = c.ChangedAtUtc, ChangedBy = c.ChangedBy })
            .ToList());

    public Task SaveAsync(ModuleCutover cutover, CancellationToken cancellationToken)
    {
        cutovers[cutovers.FindIndex(c => c.ModuleKey == cutover.ModuleKey)] = cutover;
        return Task.CompletedTask;
    }
}

internal sealed class RecordingAuditLog : IAuditLog
{
    public List<AuditEntry> Entries { get; } = [];

    public Task RecordAsync(AuditEntry entry, CancellationToken cancellationToken)
    {
        Entries.Add(entry);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<AuditEntry>> ForEntityAsync(string entityType, string entityId, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<AuditEntry>>(Entries.Where(e => e.EntityType == entityType && e.EntityId == entityId).ToList());
}

internal sealed class TestUser : ICurrentUser
{
    public string Name => "test.user";
}

internal sealed class FixedClock(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;

    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}
