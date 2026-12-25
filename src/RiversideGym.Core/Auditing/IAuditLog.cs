namespace RiversideGym.Core.Auditing;

public interface IAuditLog
{
    Task RecordAsync(AuditEntry entry, CancellationToken cancellationToken);

    Task<IReadOnlyList<AuditEntry>> ForEntityAsync(string entityType, string entityId, CancellationToken cancellationToken);
}
