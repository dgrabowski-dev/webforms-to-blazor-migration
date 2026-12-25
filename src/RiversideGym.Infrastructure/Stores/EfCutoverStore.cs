using Microsoft.EntityFrameworkCore;
using RiversideGym.Core.Cutover;
using RiversideGym.Infrastructure.Persistence;

namespace RiversideGym.Infrastructure.Stores;

internal sealed class EfCutoverStore(IDbContextFactory<GymDbContext> contextFactory) : ICutoverStore
{
    public async Task<IReadOnlyList<ModuleCutover>> GetAllAsync(CancellationToken cancellationToken)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await db.ModuleCutovers.AsNoTracking().OrderBy(c => c.ModuleKey).ToListAsync(cancellationToken);
    }

    public async Task SaveAsync(ModuleCutover cutover, CancellationToken cancellationToken)
    {
        await using var db = await contextFactory.CreateDbContextAsync(cancellationToken);
        db.ModuleCutovers.Update(cutover);
        await db.SaveChangesAsync(cancellationToken);
    }
}
