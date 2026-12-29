using AuthCheck.Infrastructure.Persistence;
using AuthCheck.Infrastructure.Persistence.Seeders;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Threading.Tasks;

namespace AuthCheck.Api.Configurations;

public static class AppRunner
{
    public static async Task RunAppAsync(this WebApplication app)
    {
        // Aplicar migraciones pendientes y ejecutar la siembra de permisos en tiempo de ejecución
        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await dbContext.Database.MigrateAsync();

            var seeder = scope.ServiceProvider.GetRequiredService<PermissionRuntimeSeeder>();
            try
            {
                Console.WriteLine("Running permissions seeder...");
                await seeder.SeedAsync();
                Console.WriteLine("Permissions seeder completed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error running permissions seeder: {ex.Message}");
                throw;
            }
        }

        if (app.Environment.IsProduction())
        {
            Console.WriteLine("In Production");
            var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
            await app.RunAsync($"http://0.0.0.0:{port}");
            return;
        }

        Console.WriteLine("In Development");
        await app.RunAsync();
    }
}
