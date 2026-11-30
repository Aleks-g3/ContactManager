using ContactManager.Server;
using ContactManager.Server.Contexts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace ContactManager.Server.Tests;

/// <summary>
/// Test host that replaces the SQL Server <see cref="ApplicationContext"/> with a
/// Sqlite in-memory database so the tests never need a real SQL Server instance.
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection;

    public CustomWebApplicationFactory()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Avoid Swagger + migration seeding (they only run in Development).
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            RemoveSqlServerDbContext(services);
            services.AddDbContext<ApplicationContext>(options => options.UseSqlite(_connection));
        });
    }

    private static void RemoveSqlServerDbContext(IServiceCollection services)
    {
        var descriptors = services
            .Where(descriptor => descriptor.ServiceType == typeof(DbContextOptions<ApplicationContext>)
                || descriptor.ServiceType == typeof(IDbContextOptionsConfiguration<ApplicationContext>))
            .ToList();

        foreach (var descriptor in descriptors)
        {
            services.Remove(descriptor);
        }
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
