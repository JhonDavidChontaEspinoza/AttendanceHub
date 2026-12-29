using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthCheck.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMultiTenancyRolesAndPermissions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "auth_check",
                table: "Permission",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "auth_check",
                table: "AspNetRoles",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "40421482-7c0a-4b1b-8059-fadd8902f34e",
                columns: new[] { "ConcurrencyStamp", "TenantId" },
                values: new object[] { "31dfb4cb-8193-48af-aa7d-444409bfba4d", new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22") });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e575",
                columns: new[] { "ConcurrencyStamp", "TenantId" },
                values: new object[] { "31ac7fc0-ed23-496e-8145-5aa745e4a4f3", new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11") });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "20becfd0-80bb-4354-9ed8-62cbc6cc0637",
                column: "ConcurrencyStamp",
                value: "12ff73ce-4883-4429-9e2a-63ca57ab9458");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e576",
                column: "ConcurrencyStamp",
                value: "35a060a1-5c18-4075-9c89-98d7d0e16955");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 2,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 3,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 4,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 5,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 6,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 7,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 8,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 9,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 10,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 11,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 12,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 13,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 14,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 15,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 16,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 17,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 18,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 19,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 20,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 21,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 22,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 23,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 24,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 25,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 26,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 27,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 28,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 29,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 30,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 31,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 32,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 33,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 34,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 35,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 36,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 37,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 38,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 39,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 40,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 41,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 42,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 43,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 44,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 45,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 46,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 47,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 48,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 49,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 50,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 51,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 52,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 53,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 54,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 55,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 56,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 57,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 58,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 59,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 60,
                column: "TenantId",
                value: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1001,
                column: "TenantId",
                value: new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1002,
                column: "TenantId",
                value: new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1003,
                column: "TenantId",
                value: new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1004,
                column: "TenantId",
                value: new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1005,
                column: "TenantId",
                value: new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1006,
                column: "TenantId",
                value: new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1007,
                column: "TenantId",
                value: new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1008,
                column: "TenantId",
                value: new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1009,
                column: "TenantId",
                value: new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1010,
                column: "TenantId",
                value: new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1011,
                column: "TenantId",
                value: new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1012,
                column: "TenantId",
                value: new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1013,
                column: "TenantId",
                value: new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1014,
                column: "TenantId",
                value: new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1015,
                column: "TenantId",
                value: new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1016,
                column: "TenantId",
                value: new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"));

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1017,
                column: "TenantId",
                value: new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"));

            migrationBuilder.CreateIndex(
                name: "IX_Permission_TenantId",
                schema: "auth_check",
                table: "Permission",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoles_TenantId",
                schema: "auth_check",
                table: "AspNetRoles",
                column: "TenantId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoles_Tenants_TenantId",
                schema: "auth_check",
                table: "AspNetRoles",
                column: "TenantId",
                principalSchema: "auth_check",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Permission_Tenants_TenantId",
                schema: "auth_check",
                table: "Permission",
                column: "TenantId",
                principalSchema: "auth_check",
                principalTable: "Tenants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoles_Tenants_TenantId",
                schema: "auth_check",
                table: "AspNetRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_Permission_Tenants_TenantId",
                schema: "auth_check",
                table: "Permission");

            migrationBuilder.DropIndex(
                name: "IX_Permission_TenantId",
                schema: "auth_check",
                table: "Permission");

            migrationBuilder.DropIndex(
                name: "IX_AspNetRoles_TenantId",
                schema: "auth_check",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "auth_check",
                table: "Permission");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "auth_check",
                table: "AspNetRoles");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "40421482-7c0a-4b1b-8059-fadd8902f34e",
                column: "ConcurrencyStamp",
                value: "d8a08976-7819-4521-b876-fa3588618c6f");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e575",
                column: "ConcurrencyStamp",
                value: "b562afff-20d9-49fc-8ff4-7877a9180029");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "20becfd0-80bb-4354-9ed8-62cbc6cc0637",
                column: "ConcurrencyStamp",
                value: "6c4a9a0f-eaee-44d3-bcb2-8c204632369b");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e576",
                column: "ConcurrencyStamp",
                value: "41a9b675-83bb-4be1-b38e-7137e7a5b3e6");
        }
    }
}
