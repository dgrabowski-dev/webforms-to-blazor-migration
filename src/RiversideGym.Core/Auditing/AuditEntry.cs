namespace RiversideGym.Core.Auditing;

/// <summary>
/// A change made through the modern app. Stored in app.AuditEntries, a table the legacy app never had.
/// </summary>
public sealed class AuditEntry
{
    public long Id { get; init; }

    public required string EntityType { get; init; }

    public required string EntityId { get; init; }

    public required string Action { get; init; }

    /// <summary>Human-readable list of changed fields, for example "Email: 'a@x.com' -> 'b@x.com'".</summary>
    public required string Changes { get; init; }

    public required string ChangedBy { get; init; }

    public DateTimeOffset ChangedAtUtc { get; init; }
}
