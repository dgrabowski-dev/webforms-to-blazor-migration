using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RiversideGym.Core.Auditing;
using RiversideGym.Core.Cutover;
using RiversideGym.Core.Members;
using RiversideGym.Infrastructure.Persistence;
using RiversideGym.Infrastructure.Stores;

namespace RiversideGym.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContextFactory<GymDbContext>(options => ConfigureSqlServer(options, connectionString));
        services.AddSingleton<IMemberStore, EfMemberStore>();
        services.AddSingleton<ICutoverStore, EfCutoverStore>();
        services.AddSingleton<IAuditLog, EfAuditLog>();
        return services;
    }

    internal static void ConfigureSqlServer(DbContextOptionsBuilder options, string connectionString) =>
        options.UseSqlServer(connectionString, sql =>
        {
            // Keep EF's own bookkeeping in the app schema too, away from the legacy dbo tables.
            sql.MigrationsHistoryTable("__EFMigrationsHistory", GymDbContext.AppSchema);
            sql.EnableRetryOnFailure();
        });
}
