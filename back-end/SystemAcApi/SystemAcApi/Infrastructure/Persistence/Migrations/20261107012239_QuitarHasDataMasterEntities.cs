using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SystemAcApi.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class QuitarHasDataMasterEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // No eliminamos los datos de las tablas tipo_comida y tipo_movimiento en base de datos.
            // La inicialización y actualización de estos catálogos pasa a ser gestionada
            // de forma idempotente por DatabaseSeeder (TiposComidaSeeder y TiposMovimientoSeeder).
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
        }
    }
}
