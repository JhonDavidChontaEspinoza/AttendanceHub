using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AuthCheck.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMultiTenancy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "TenantId",
                schema: "auth_check",
                table: "AspNetUsers",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "Tenants",
                schema: "auth_check",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Domain = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tenants", x => x.Id);
                });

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
                columns: new[] { "ConcurrencyStamp", "TenantId" },
                values: new object[] { "6c4a9a0f-eaee-44d3-bcb2-8c204632369b", new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22") });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e576",
                columns: new[] { "ConcurrencyStamp", "TenantId" },
                values: new object[] { "41a9b675-83bb-4be1-b38e-7137e7a5b3e6", new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11") });

            migrationBuilder.InsertData(
                schema: "auth_check",
                table: "Tenants",
                columns: new[] { "Id", "Code", "CreatedAt", "Domain", "Name" },
                values: new object[,]
                {
                    { new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"), "EMPABC", new DateTime(2025, 1, 15, 15, 30, 0, 0, DateTimeKind.Utc), "abc.tuapp.com", "Empresa ABC" },
                    { new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"), "DISTXYZ", new DateTime(2025, 2, 20, 19, 45, 0, 0, DateTimeKind.Utc), "xyz.tuapp.com", "Distribuidora XYZ" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_TenantId",
                schema: "auth_check",
                table: "AspNetUsers",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Tenants_Code",
                schema: "auth_check",
                table: "Tenants",
                column: "Code",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Tenants_TenantId",
                schema: "auth_check",
                table: "AspNetUsers",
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
                name: "FK_AspNetUsers_Tenants_TenantId",
                schema: "auth_check",
                table: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Tenants",
                schema: "auth_check");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_TenantId",
                schema: "auth_check",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "TenantId",
                schema: "auth_check",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "40421482-7c0a-4b1b-8059-fadd8902f34e",
                column: "ConcurrencyStamp",
                value: null);

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e575",
                column: "ConcurrencyStamp",
                value: null);

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "20becfd0-80bb-4354-9ed8-62cbc6cc0637",
                column: "ConcurrencyStamp",
                value: "e825bb9b-5613-4b8a-85f8-c76347438c5b");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e576",
                column: "ConcurrencyStamp",
                value: "fdfe8def-9377-4825-9a01-b83d8ae41e25");
        }
    }
}
