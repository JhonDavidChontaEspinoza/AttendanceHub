using Microsoft.EntityFrameworkCore;
using SystemAcApi.Domain.Entities;

namespace SystemAcApi.Infrastructure.Persistence.Seeders;

public static class CategoriasSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext, CancellationToken ct = default)
    {
        var existing = await dbContext.Categorias.FirstOrDefaultAsync(x => x.Id == 1L, ct);
        if (existing is null)
        {
            dbContext.Categorias.Add(new Categoria
            {
                Id = 1L,
                Nombre = "General",
                Descripcion = "Categoría general de productos e insumos",
                Activo = true
            });
            await dbContext.SaveChangesAsync(ct);
        }
    }
}
