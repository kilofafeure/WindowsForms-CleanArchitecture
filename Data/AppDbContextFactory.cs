using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.Text.Json;

namespace Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                ?? GetConfiguredConnectionString();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            return new AppDbContext(options);
        }

        private static string GetConfiguredConnectionString()
        {
            var currentDirectory = Directory.GetCurrentDirectory();
            var configurationPaths = new[]
            {
                Path.Combine(AppContext.BaseDirectory, "appsettings.json"),
                Path.Combine(currentDirectory, "appsettings.json"),
                Path.Combine(currentDirectory, "WindowsFormsCleanArchitecture", "appsettings.json")
            };

            var configurationPath = configurationPaths.FirstOrDefault(File.Exists)
                ?? throw new FileNotFoundException(
                    "Could not locate appsettings.json for EF Core design-time operations.");

            using var configuration = JsonDocument.Parse(File.ReadAllText(configurationPath));
            if (configuration.RootElement.TryGetProperty("ConnectionStrings", out var connectionStrings)
                && connectionStrings.TryGetProperty("DefaultConnection", out var connectionString))
            {
                return connectionString.GetString()
                    ?? throw new InvalidOperationException(
                        "Connection string 'DefaultConnection' is empty.");
            }

            throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not configured.");
        }
    }
}
