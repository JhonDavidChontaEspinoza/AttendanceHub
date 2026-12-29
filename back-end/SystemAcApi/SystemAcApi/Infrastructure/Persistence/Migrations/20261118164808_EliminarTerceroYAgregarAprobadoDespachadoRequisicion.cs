using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SystemAcApi.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EliminarTerceroYAgregarAprobadoDespachadoRequisicion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_movimiento_cabecera_tercero_TerceroId",
                schema: "system_ac",
                table: "movimiento_cabecera");

            migrationBuilder.DropForeignKey(
                name: "FK_requisicion_tercero_SolicitanteId",
                schema: "system_ac",
                table: "requisicion");

            migrationBuilder.DropTable(
                name: "tercero",
                schema: "system_ac");

            migrationBuilder.DropIndex(
                name: "IX_requisicion_SolicitanteId",
                schema: "system_ac",
                table: "requisicion");

            migrationBuilder.DropIndex(
                name: "IX_movimiento_cabecera_TerceroId",
                schema: "system_ac",
                table: "movimiento_cabecera");

            migrationBuilder.DropColumn(
                name: "SolicitanteId",
                schema: "system_ac",
                table: "requisicion");

            migrationBuilder.DropColumn(
                name: "TerceroId",
                schema: "system_ac",
                table: "movimiento_cabecera");

            migrationBuilder.AddColumn<string>(
                name: "AprobadoPor",
                schema: "system_ac",
                table: "requisicion",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DespachadoPor",
                schema: "system_ac",
                table: "requisicion",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AprobadoPor",
                schema: "system_ac",
                table: "requisicion");

            migrationBuilder.DropColumn(
                name: "DespachadoPor",
                schema: "system_ac",
                table: "requisicion");

            migrationBuilder.AddColumn<long>(
                name: "SolicitanteId",
                schema: "system_ac",
                table: "requisicion",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "TerceroId",
                schema: "system_ac",
                table: "movimiento_cabecera",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "tercero",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Documento = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    EsProveedor = table.Column<bool>(type: "boolean", nullable: false),
                    EsSolicitante = table.Column<bool>(type: "boolean", nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Nombre = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tercero", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_requisicion_SolicitanteId",
                schema: "system_ac",
                table: "requisicion",
                column: "SolicitanteId");

            migrationBuilder.CreateIndex(
                name: "IX_movimiento_cabecera_TerceroId",
                schema: "system_ac",
                table: "movimiento_cabecera",
                column: "TerceroId");

            migrationBuilder.CreateIndex(
                name: "IX_tercero_Documento",
                schema: "system_ac",
                table: "tercero",
                column: "Documento",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_movimiento_cabecera_tercero_TerceroId",
                schema: "system_ac",
                table: "movimiento_cabecera",
                column: "TerceroId",
                principalSchema: "system_ac",
                principalTable: "tercero",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_requisicion_tercero_SolicitanteId",
                schema: "system_ac",
                table: "requisicion",
                column: "SolicitanteId",
                principalSchema: "system_ac",
                principalTable: "tercero",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
