using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AuthCheck.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddData01 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "20becfd0-80bb-4354-9ed8-62cbc6cc0637",
                columns: new[] { "ConcurrencyStamp", "Email", "NormalizedEmail" },
                values: new object[] { "597e81cb-f7fb-43b6-91a3-44367f60649b", "jhon_david_chonta@hotmail.com", "JHON_DAVID_CHONTA@HOTMAIL.COM" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e576",
                columns: new[] { "ConcurrencyStamp", "Email", "NormalizedEmail" },
                values: new object[] { "76dd616c-baa0-4c74-842d-050198fe85a4", "john.doe.30072025@gmail.com", "JOHN.DOE.30072025@GMAIL.COM" });

            migrationBuilder.InsertData(
                schema: "auth_check",
                table: "Permission",
                columns: new[] { "Id", "ControlType", "Icon", "KeyName", "Order", "ParentId", "Path" },
                values: new object[,]
                {
                    { 59, "menu-left", "mdi-account-multiple", "shared_sidebar_label.contact_management", 14, null, "#" },
                    { 60, "menu-left", null, "shared_sidebar_label.contact_requests", 59, 59, "/contact-management/contact-request" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "20becfd0-80bb-4354-9ed8-62cbc6cc0637",
                columns: new[] { "ConcurrencyStamp", "Email", "NormalizedEmail" },
                values: new object[] { "9dbc0562-892b-40ae-8ef5-8fcafb131bb3", "pepe@authcheck.com", "PEPE@AUTHCHECK.COM" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e576",
                columns: new[] { "ConcurrencyStamp", "Email", "NormalizedEmail" },
                values: new object[] { "57974e2c-12ff-4a91-be76-7606f761c965", "admin@authcheck.com", "ADMIN@AUTHCHECK.COM" });
        }
    }
}
