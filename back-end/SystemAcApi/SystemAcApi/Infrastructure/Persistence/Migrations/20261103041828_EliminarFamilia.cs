using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SystemAcApi.Common.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EliminarFamilia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_producto_familia_FamiliaId",
                schema: "system_ac",
                table: "producto");

            migrationBuilder.DropTable(
                name: "familia",
                schema: "system_ac");

            migrationBuilder.DropIndex(
                name: "IX_producto_FamiliaId",
                schema: "system_ac",
                table: "producto");

            migrationBuilder.DropColumn(
                name: "FamiliaId",
                schema: "system_ac",
                table: "producto");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "familia",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    Codigo = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_familia", x => x.Id);
                });

            migrationBuilder.InsertData(
                schema: "system_ac",
                table: "familia",
                columns: new[] { "Id", "Activo", "Codigo", "CreadoEn", "CreadoPor", "ModificadoEn", "ModificadoPor", "Nombre" },
                values: new object[] { 0L, true, "000", DateTime.UnixEpoch, "migration", null, null, "Sin familia" });

            migrationBuilder.AddColumn<long>(
                name: "FamiliaId",
                schema: "system_ac",
                table: "producto",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_producto_FamiliaId",
                schema: "system_ac",
                table: "producto",
                column: "FamiliaId");

            migrationBuilder.CreateIndex(
                name: "IX_familia_Codigo",
                schema: "system_ac",
                table: "familia",
                column: "Codigo",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_producto_familia_FamiliaId",
                schema: "system_ac",
                table: "producto",
                column: "FamiliaId",
                principalSchema: "system_ac",
                principalTable: "familia",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
