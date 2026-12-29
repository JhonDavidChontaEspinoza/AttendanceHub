using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SystemAcApi.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAsistenciaTerminal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "empleado",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TipoDocumento = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    NumeroDocumento = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CodigoRfid = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    Nombres = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Apellidos = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Cargo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    OperacionId = table.Column<long>(type: "bigint", nullable: true),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_empleado", x => x.Id);
                    table.ForeignKey(
                        name: "FK_empleado_operacion_campamento_OperacionId",
                        column: x => x.OperacionId,
                        principalSchema: "system_ac",
                        principalTable: "operacion_campamento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "terminal_marcacion",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Codigo = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Ubicacion = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    OperacionId = table.Column<long>(type: "bigint", nullable: true),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_terminal_marcacion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_terminal_marcacion_operacion_campamento_OperacionId",
                        column: x => x.OperacionId,
                        principalSchema: "system_ac",
                        principalTable: "operacion_campamento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "marcacion_asistencia",
                schema: "system_ac",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpleadoId = table.Column<long>(type: "bigint", nullable: false),
                    TerminalId = table.Column<long>(type: "bigint", nullable: true),
                    OperacionId = table.Column<long>(type: "bigint", nullable: true),
                    TipoMarcacion = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    MetodoIdentificacion = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    CodigoLeido = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    FechaHoraUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaJornada = table.Column<DateOnly>(type: "date", nullable: false),
                    Notas = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    EsAlerta = table.Column<bool>(type: "boolean", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreadoPor = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ModificadoEn = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModificadoPor = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_marcacion_asistencia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_marcacion_asistencia_empleado_EmpleadoId",
                        column: x => x.EmpleadoId,
                        principalSchema: "system_ac",
                        principalTable: "empleado",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_marcacion_asistencia_operacion_campamento_OperacionId",
                        column: x => x.OperacionId,
                        principalSchema: "system_ac",
                        principalTable: "operacion_campamento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_marcacion_asistencia_terminal_marcacion_TerminalId",
                        column: x => x.TerminalId,
                        principalSchema: "system_ac",
                        principalTable: "terminal_marcacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_empleado_CodigoRfid",
                schema: "system_ac",
                table: "empleado",
                column: "CodigoRfid",
                unique: true,
                filter: "\"CodigoRfid\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_empleado_NumeroDocumento",
                schema: "system_ac",
                table: "empleado",
                column: "NumeroDocumento",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_empleado_OperacionId",
                schema: "system_ac",
                table: "empleado",
                column: "OperacionId");

            migrationBuilder.CreateIndex(
                name: "IX_marcacion_asistencia_EmpleadoId_FechaJornada",
                schema: "system_ac",
                table: "marcacion_asistencia",
                columns: new[] { "EmpleadoId", "FechaJornada" });

            migrationBuilder.CreateIndex(
                name: "IX_marcacion_asistencia_FechaHoraUtc",
                schema: "system_ac",
                table: "marcacion_asistencia",
                column: "FechaHoraUtc");

            migrationBuilder.CreateIndex(
                name: "IX_marcacion_asistencia_OperacionId",
                schema: "system_ac",
                table: "marcacion_asistencia",
                column: "OperacionId");

            migrationBuilder.CreateIndex(
                name: "IX_marcacion_asistencia_TerminalId",
                schema: "system_ac",
                table: "marcacion_asistencia",
                column: "TerminalId");

            migrationBuilder.CreateIndex(
                name: "IX_terminal_marcacion_Codigo",
                schema: "system_ac",
                table: "terminal_marcacion",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_terminal_marcacion_OperacionId",
                schema: "system_ac",
                table: "terminal_marcacion",
                column: "OperacionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "marcacion_asistencia",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "empleado",
                schema: "system_ac");

            migrationBuilder.DropTable(
                name: "terminal_marcacion",
                schema: "system_ac");
        }
    }
}
