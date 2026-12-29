using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthCheck.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCompositeRoleAndUserIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UserNameIndex",
                schema: "auth_check",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "RoleNameIndex",
                schema: "auth_check",
                table: "AspNetRoles");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "40421482-7c0a-4b1b-8059-fadd8902f34e",
                column: "ConcurrencyStamp",
                value: "5bae2fd0-670a-4c08-b9d6-9517e9952730");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e575",
                column: "ConcurrencyStamp",
                value: "e55d01ef-49cf-4983-baf7-47b1f8991954");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "20becfd0-80bb-4354-9ed8-62cbc6cc0637",
                column: "ConcurrencyStamp",
                value: "185bc981-ef2e-435d-9fae-ae17c04a62dd");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e576",
                column: "ConcurrencyStamp",
                value: "2654e617-ed1e-40b3-afe8-c1aad64278de");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                schema: "auth_check",
                table: "AspNetUsers",
                columns: new[] { "NormalizedUserName", "TenantId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                schema: "auth_check",
                table: "AspNetRoles",
                columns: new[] { "NormalizedName", "TenantId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UserNameIndex",
                schema: "auth_check",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "RoleNameIndex",
                schema: "auth_check",
                table: "AspNetRoles");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "40421482-7c0a-4b1b-8059-fadd8902f34e",
                column: "ConcurrencyStamp",
                value: "31dfb4cb-8193-48af-aa7d-444409bfba4d");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e575",
                column: "ConcurrencyStamp",
                value: "31ac7fc0-ed23-496e-8145-5aa745e4a4f3");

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

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                schema: "auth_check",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                schema: "auth_check",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);
        }
    }
}
