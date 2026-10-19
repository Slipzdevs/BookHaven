using BookHaven.Api.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MySqlConnector;

namespace BookHaven.Api.Tests;

public class ApiFactory : WebApplicationFactory<Program>
{
    private static string GetTestConnectionString()
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<ApiFactory>()
            .Build();

        var connectionString = configuration.GetConnectionString("BookHavenTestDb");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'BookHavenTestDb' is missing from the test project's user-secrets.");
        }

        RequireTestDatabase(new MySqlConnectionStringBuilder(connectionString).Database);
        return connectionString;
    }

    private static void RequireTestDatabase(string databaseName)
    {
        if (!databaseName.EndsWith("_test", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                $"Refusing to run: database '{databaseName}' does not end with '_test'.");
        }
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:BookHavenDb"] = GetTestConnectionString()
            });
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using var scope = host.Services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        RequireTestDatabase(database.Database.GetDbConnection().Database);
        database.Database.Migrate();

        return host;
    }

    public void ResetBooks()
    {
        using var scope = Services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        RequireTestDatabase(database.Database.GetDbConnection().Database);
        database.Books.ExecuteDelete();
    }
}
