using RiversideGym.Core.Auditing;
using RiversideGym.Core.Common;

namespace RiversideGym.Core.Cutover;

/// <summary>Moves modules between the legacy and modern apps, and back again if something goes wrong.</summary>
public sealed class CutoverService(ICutoverStore store, IAuditLog auditLog, ICurrentUser currentUser, TimeProvider clock)
{
    public const string AuditEntityType = "ModuleCutover";

    public Task<IReadOnlyList<ModuleCutover>> GetAllAsync(CancellationToken cancellationToken) =>
        store.GetAllAsync(cancellationToken);

    public async Task<bool> IsOnModernAsync(string moduleKey, CancellationToken cancellationToken)
    {
        var all = await store.GetAllAsync(cancellationToken);
        return all.Any(c => c.ModuleKey == moduleKey && c.Target == CutoverTarget.Modern);
    }

    public async Task<Result<ModuleCutover>> SwitchAsync(string moduleKey, CutoverTarget target, CancellationToken cancellationToken)
    {
        var cutover = (await store.GetAllAsync(cancellationToken)).SingleOrDefault(c => c.ModuleKey == moduleKey);
        if (cutover is null)
        {
            return Result.Failure<ModuleCutover>($"Unknown module '{moduleKey}'.");
        }

        if (target == CutoverTarget.Modern && !AppModule.ImplementedInModernApp.Contains(moduleKey))
        {
            return Result.Failure<ModuleCutover>($"The '{moduleKey}' module has not been built in the modern app yet.");
        }

        if (cutover.Target == target)
        {
            return Result.Success(cutover);
        }

        var previous = cutover.Target;
        cutover.Target = target;
        cutover.ChangedAtUtc = clock.GetUtcNow();
        cutover.ChangedBy = currentUser.Name;
        await store.SaveAsync(cutover, cancellationToken);

        await auditLog.RecordAsync(
            new AuditEntry
            {
                EntityType = AuditEntityType,
                EntityId = moduleKey,
                Action = "Switched",
                Changes = $"Target: '{previous}' -> '{target}'",
                ChangedBy = currentUser.Name,
                ChangedAtUtc = cutover.ChangedAtUtc,
            },
            cancellationToken);

        return Result.Success(cutover);
    }
}
