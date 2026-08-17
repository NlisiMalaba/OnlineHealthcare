using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace HealthPlatform.Infrastructure.Persistence;

public sealed class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(ResolveContentRoot())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured. " +
                "Set it in the gitignored appsettings.Development.json or as " +
                "environment variable ConnectionStrings__DefaultConnection.");
        }

        var builder = new DbContextOptionsBuilder<ApplicationDbContext>();
        builder.UseNpgsql(connectionString);
        return new ApplicationDbContext(builder.Options);
    }

    private static string ResolveContentRoot()
    {
        var cwd = Directory.GetCurrentDirectory();
        if (HasAppSettings(cwd))
        {
            return cwd;
        }

        var apiRoot = Path.GetFullPath(Path.Combine(cwd, "..", "HealthPlatform.API"));
        return Directory.Exists(apiRoot) ? apiRoot : cwd;
    }

    private static bool HasAppSettings(string directory) =>
        File.Exists(Path.Combine(directory, "appsettings.json"))
        || File.Exists(Path.Combine(directory, "appsettings.Development.json"));
}
