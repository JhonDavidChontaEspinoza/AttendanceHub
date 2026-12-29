using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SystemAcApi.Common.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class QuitarListaPrecio : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_requisicion_lista_precio_ListaPrecioId",
                schema: "system_ac",
                table: "requisicion");

            migrationBuilder.DropTable(
                name: "lista_precio_detalle",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "lista_precio",
                schema: "system_ac");

            migrationBuilder.DropIndex(
                name: "IX_requisicion_ListaPrecioId",
                schema: "system_ac",
                table: "requisicion");

            migrationBuilder.DropColumn(
                name: "ListaPrecioId",
                schema: "system_ac",
                table: "requisicion");

            migrationBuilder.RenameColumn(
                name: "PrecioLista",
                schema: "system_ac",
                table: "requisicion_detalle",
                newName: "CostoUnitario");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CostoUnitario",
                schema: "system_ac",
                table: "requisicion_detalle",
                newName: "PrecioLista");

            migrationBuilder.AddColumn<long>(
                name: "ListaPrecioId",
                schema: "system_ac",
                table: "requisicion",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateTable(
                name: "lista_precio",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CalendarioCosto = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: true),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(240)", maxLength: 240, nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Periodo = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lista_precio", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "lista_precio_detalle",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ListaPrecioId = table.Column<long>(type: "bigint", nullable: false),
                    ProductoId = table.Column<long>(type: "bigint", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Valor = table.Column<decimal>(type: "numeric(18,6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_lista_precio_detalle", x => x.Id);
                    table.ForeignKey(
                        name: "FK_lista_precio_detalle_lista_precio_ListaPrecioId",
                        column: x => x.ListaPrecioId,
                        principalSchema: "system_ac",
                        principalTable: "lista_precio",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_lista_precio_detalle_producto_ProductoId",
                        column: x => x.ProductoId,
                        principalSchema: "system_ac",
                        principalTable: "producto",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_requisicion_ListaPrecioId",
                schema: "system_ac",
                table: "requisicion",
                column: "ListaPrecioId");

            migrationBuilder.CreateIndex(
                name: "IX_lista_precio_Periodo",
                schema: "system_ac",
                table: "lista_precio",
                column: "Periodo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lista_precio_detalle_ListaPrecioId_ProductoId",
                schema: "system_ac",
                table: "lista_precio_detalle",
                columns: new[] { "ListaPrecioId", "ProductoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_lista_precio_detalle_ProductoId",
                schema: "system_ac",
                table: "lista_precio_detalle",
                column: "ProductoId");

            migrationBuilder.AddForeignKey(
                name: "FK_requisicion_lista_precio_ListaPrecioId",
                schema: "system_ac",
                table: "requisicion",
                column: "ListaPrecioId",
                principalSchema: "system_ac",
                principalTable: "lista_precio",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
