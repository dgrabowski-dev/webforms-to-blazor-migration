using Microsoft.EntityFrameworkCore;
using RiversideGym.Core.Auditing;
using RiversideGym.Core.Cutover;
using RiversideGym.Core.Members;

namespace RiversideGym.Infrastructure.Persistence;

/// <summary>
/// One context over two kinds of table:
/// <list type="bullet">
/// <item>Legacy tables in <c>dbo</c>, created by the old SQL scripts. Mapped, but excluded from migrations.</item>
/// <item>New tables in <c>app</c>, owned by this app's EF Core migrations.</item>
/// </list>
/// Only the legacy tables a migrated module needs are mapped. Classes and bookings are added when that module moves.
/// </summary>
public sealed class GymDbContext(DbContextOptions<GymDbContext> options) : DbContext(options)
{
    public const string AppSchema = "app";
    public const string LegacySchema = "dbo";

    public DbSet<Member> Members => Set<Member>();

    public DbSet<ModuleCutover> ModuleCutovers => Set<ModuleCutover>();

    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(AppSchema);

        modelBuilder.Entity<Member>(member =>
        {
            member.ToTable("Members", LegacySchema, table => table.ExcludeFromMigrations());
            member.HasKey(m => m.MemberId);
            member.Property(m => m.FirstName).HasMaxLength(50);
            member.Property(m => m.LastName).HasMaxLength(50);
            member.Property(m => m.Email).HasMaxLength(256);
            member.Property(m => m.Phone).HasMaxLength(30);
            member.Property(m => m.MembershipType).HasConversion<string>().HasMaxLength(20);
            member.Property(m => m.JoinedOn).HasColumnType("datetime");
            member.Ignore(m => m.FullName);
        });

        modelBuilder.Entity<ModuleCutover>(cutover =>
        {
            cutover.ToTable("ModuleCutover");
            cutover.HasKey(c => c.ModuleKey);
            cutover.Property(c => c.ModuleKey).HasMaxLength(50);
            cutover.Property(c => c.Target).HasConversion<string>().HasMaxLength(10);
            cutover.Property(c => c.ChangedBy).HasMaxLength(256);

            // Every module starts on the legacy app. Moving one is a data change, not a deployment.
            var seededAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
            cutover.HasData(AppModule.All.Select(key => new ModuleCutover
            {
                ModuleKey = key,
                Target = CutoverTarget.Legacy,
                ChangedAtUtc = seededAt,
                ChangedBy = "initial migration",
            }));
        });

        modelBuilder.Entity<AuditEntry>(audit =>
        {
            audit.ToTable("AuditEntries");
            audit.HasKey(a => a.Id);
            audit.Property(a => a.EntityType).HasMaxLength(50);
            audit.Property(a => a.EntityId).HasMaxLength(50);
            audit.Property(a => a.Action).HasMaxLength(20);
            audit.Property(a => a.ChangedBy).HasMaxLength(256);
            audit.HasIndex(a => new { a.EntityType, a.EntityId, a.ChangedAtUtc });
        });
    }
}
