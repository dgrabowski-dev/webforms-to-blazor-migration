using Microsoft.EntityFrameworkCore;
using RiversideGym.Core.Auditing;
using RiversideGym.Infrastructure.Persistence;

namespace RiversideGym.Infrastructure.Stores;

internal sealed class EfAuditLog(IDbContextFactory<GymDbContext> contextFactory) : IAuditLog
{
    public async Task RecordAsync(AuditEntry entry, CancellationToken cancellationToken)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        db.AuditEntries.Add(entry);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<AuditEntry>> ForEntityAsync(string entityType, string entityId, CancellationToken cancellationToken)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await db.AuditEntries.AsNoTracking()
            .Where(a => a.EntityType == entityType && a.EntityId == entityId)
            .OrderByDescending(a => a.ChangedAtUtc)
            .ToListAsync(cancellationToken);
    }
}
