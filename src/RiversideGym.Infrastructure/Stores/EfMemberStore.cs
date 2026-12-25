using Microsoft.EntityFrameworkCore;
using RiversideGym.Core.Members;
using RiversideGym.Infrastructure.Persistence;

namespace RiversideGym.Infrastructure.Stores;

/// <summary>
/// Uses a short-lived DbContext per call. In Blazor Server a scoped service lives as long as the
/// user's circuit, so a scoped DbContext would be shared across every action on the page.
/// </summary>
internal sealed class EfMemberStore(IDbContextFactory<GymDbContext> contextFactory) : IMemberStore
{
    public async Task<IReadOnlyList<Member>> SearchAsync(string? term, CancellationToken cancellationToken)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        var query = db.Members.AsNoTracking();

        if (!string.IsNullOrEmpty(term))
        {
            // Unlike the legacy LIKE '%' + @Term + '%', Contains escapes % and _.
            query = query.Where(m => m.FirstName.Contains(term) || m.LastName.Contains(term) || m.Email.Contains(term));
        }

        return await query
            .OrderBy(m => m.LastName).ThenBy(m => m.FirstName).ThenBy(m => m.MemberId)
            .ToListAsync(cancellationToken);
    }

    public async Task<Member?> FindAsync(int memberId, CancellationToken cancellationToken)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await db.Members.AsNoTracking().SingleOrDefaultAsync(m => m.MemberId == memberId, cancellationToken);
    }

    public async Task<bool> EmailInUseAsync(string email, int? exceptMemberId, CancellationToken cancellationToken)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await db.Members.AnyAsync(
            m => m.Email == email && (exceptMemberId == null || m.MemberId != exceptMemberId),
            cancellationToken);
    }

    public async Task<Member> AddAsync(Member member, CancellationToken cancellationToken)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        db.Members.Add(member);
        await db.SaveChangesAsync(cancellationToken);
        return member;
    }

    public async Task UpdateAsync(Member member, CancellationToken cancellationToken)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        db.Members.Update(member);
        await db.SaveChangesAsync(cancellationToken);
    }
}
