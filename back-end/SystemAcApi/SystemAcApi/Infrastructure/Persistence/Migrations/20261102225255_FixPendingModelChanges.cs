using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SystemAcApi.Common.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixPendingModelChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "system_ac",
                table: "tipo_comida",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreadoEn",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                schema: "system_ac",
                table: "tipo_comida",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreadoEn",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                schema: "system_ac",
                table: "tipo_comida",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreadoEn",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                schema: "system_ac",
                table: "tipo_movimiento",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreadoEn",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                schema: "system_ac",
                table: "tipo_movimiento",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreadoEn",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                schema: "system_ac",
                table: "tipo_movimiento",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreadoEn",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                schema: "system_ac",
                table: "tipo_movimiento",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreadoEn",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                schema: "system_ac",
                table: "tipo_movimiento",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreadoEn",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                schema: "system_ac",
                table: "tipo_movimiento",
                keyColumn: "Id",
                keyValue: 6L,
                column: "CreadoEn",
                value: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "system_ac",
                table: "tipo_comida",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreadoEn",
                value: new DateTime(2026, 11, 2, 22, 48, 51, 632, DateTimeKind.Utc).AddTicks(8528));

            migrationBuilder.UpdateData(
                schema: "system_ac",
                table: "tipo_comida",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreadoEn",
                value: new DateTime(2026, 11, 2, 22, 48, 51, 632, DateTimeKind.Utc).AddTicks(8966));

            migrationBuilder.UpdateData(
                schema: "system_ac",
                table: "tipo_comida",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreadoEn",
                value: new DateTime(2026, 11, 2, 22, 48, 51, 632, DateTimeKind.Utc).AddTicks(8967));

            migrationBuilder.UpdateData(
                schema: "system_ac",
                table: "tipo_movimiento",
                keyColumn: "Id",
                keyValue: 1L,
                column: "CreadoEn",
                value: new DateTime(2026, 11, 2, 22, 48, 51, 633, DateTimeKind.Utc).AddTicks(2864));

            migrationBuilder.UpdateData(
                schema: "system_ac",
                table: "tipo_movimiento",
                keyColumn: "Id",
                keyValue: 2L,
                column: "CreadoEn",
                value: new DateTime(2026, 11, 2, 22, 48, 51, 633, DateTimeKind.Utc).AddTicks(3292));

            migrationBuilder.UpdateData(
                schema: "system_ac",
                table: "tipo_movimiento",
                keyColumn: "Id",
                keyValue: 3L,
                column: "CreadoEn",
                value: new DateTime(2026, 11, 2, 22, 48, 51, 633, DateTimeKind.Utc).AddTicks(3293));

            migrationBuilder.UpdateData(
                schema: "system_ac",
                table: "tipo_movimiento",
                keyColumn: "Id",
                keyValue: 4L,
                column: "CreadoEn",
                value: new DateTime(2026, 11, 2, 22, 48, 51, 633, DateTimeKind.Utc).AddTicks(3294));

            migrationBuilder.UpdateData(
                schema: "system_ac",
                table: "tipo_movimiento",
                keyColumn: "Id",
                keyValue: 5L,
                column: "CreadoEn",
                value: new DateTime(2026, 11, 2, 22, 48, 51, 633, DateTimeKind.Utc).AddTicks(3295));

            migrationBuilder.UpdateData(
                schema: "system_ac",
                table: "tipo_movimiento",
                keyColumn: "Id",
                keyValue: 6L,
                column: "CreadoEn",
                value: new DateTime(2026, 11, 2, 22, 48, 51, 633, DateTimeKind.Utc).AddTicks(3296));
        }
    }
}
