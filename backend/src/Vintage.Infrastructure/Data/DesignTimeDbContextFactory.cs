using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Vintage.Infrastructure.Data;

/// <summary>
/// Used only by `dotnet ef` tooling. Reads VINTAGE_DB_CONNECTION if set (needed for `database update`);
/// generating migrations/scripts does not open a connection.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var cs = Environment.GetEnvironmentVariable("VINTAGE_DB_CONNECTION")
                 ?? "Host=localhost;Port=5432;Database=Vintage;Username=postgres";
        var options = new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(cs).UseSnakeCaseNamingConvention().Options;
        return new AppDbContext(options);
    }
}
