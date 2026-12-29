using Microsoft.EntityFrameworkCore;
using SystemAcApi.Infrastructure.Persistence.Seeders;

namespace SystemAcApi.Configurations;

public static class AppRunner
{
    public static async Task RunAppAsync(this WebApplication app)
    {
        // Ejecutar migraciones pendientes y seeders
        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            await dbContext.Database.MigrateAsync();
            await DatabaseSeeder.SeedAllAsync(dbContext);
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
