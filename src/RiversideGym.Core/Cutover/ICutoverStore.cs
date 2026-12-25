namespace RiversideGym.Core.Cutover;

public interface ICutoverStore
{
    Task<IReadOnlyList<ModuleCutover>> GetAllAsync(CancellationToken cancellationToken);

    Task SaveAsync(ModuleCutover cutover, CancellationToken cancellationToken);
}
