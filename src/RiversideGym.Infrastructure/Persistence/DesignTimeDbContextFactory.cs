using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace RiversideGym.Infrastructure.Persistence;

/// <summary>
/// Lets `dotnet ef` build the model without starting the web app.
/// The connection string is only used by commands that touch a database, such as `database update`.
/// </summary>
internal sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<GymDbContext>
{
    public GymDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Gym")
            ?? "Server=localhost,1433;Database=RiversideGym;Integrated Security=True;TrustServerCertificate=True";

        var options = new DbContextOptionsBuilder<GymDbContext>();
        DependencyInjection.ConfigureSqlServer(options, connectionString);
        return new GymDbContext(options.Options);
    }
}
