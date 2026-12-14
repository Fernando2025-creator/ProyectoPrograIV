using CafeteriaMVC.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CafeteriaMVC.Tests;

/// <summary>
/// Fábrica de la aplicación para pruebas de integración.
/// Usa una base de datos LocalDB aislada por ejecución y la elimina al terminar.
/// </summary>
public sealed class CafeteriaWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databaseName = $"CafeteriaAuroraDb_Test_{Guid.NewGuid():N}";

    private string ConnectionString =>
        $"Server=(localdb)\\MSSQLLocalDB;Database={_databaseName};Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Development evita la redirección HTTPS dentro del servidor de pruebas.
        builder.UseEnvironment("Development");

        builder.ConfigureServices(services =>
        {
            var descriptores = services
                .Where(descriptor =>
                    descriptor.ServiceType == typeof(ApplicationDbContext) ||
                    descriptor.ServiceType == typeof(DbContextOptions<ApplicationDbContext>) ||
                    descriptor.ServiceType == typeof(DbContextOptions))
                .ToList();

            foreach (var descriptor in descriptores)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(ConnectionString));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (!disposing)
        {
            return;
        }

        try
        {
            using var context = new ApplicationDbContext(
                new DbContextOptionsBuilder<ApplicationDbContext>()
                    .UseSqlServer(ConnectionString)
                    .Options);

            context.Database.EnsureDeleted();
        }
        catch
        {
            // Limpieza best effort: si LocalDB ya liberó la base, no afecta el resultado.
        }
    }
}
