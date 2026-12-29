using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthCheck.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateTenantMetadataAndPermissionIcons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "40421482-7c0a-4b1b-8059-fadd8902f34e",
                column: "ConcurrencyStamp",
                value: "abcb95ce-7b84-4663-b1fd-ec9136301526");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e575",
                column: "ConcurrencyStamp",
                value: "00f93a24-cfa5-465f-b74d-f70e41d8833d");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "20becfd0-80bb-4354-9ed8-62cbc6cc0637",
                column: "ConcurrencyStamp",
                value: "f0bf469e-1b90-4082-b177-e98c9bb547f1");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e576",
                column: "ConcurrencyStamp",
                value: "59a526aa-9659-42fb-b898-fbf8014d2f81");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1001,
                column: "Icon",
                value: "LayoutDashboard");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1002,
                column: "Icon",
                value: "package");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Tenants",
                keyColumn: "Id",
                keyValue: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"),
                columns: new[] { "Code", "Domain", "Name" },
                values: new object[] { "MASTER", "master.tuapp.com", "Master Tenant" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1001,
                column: "Icon",
                value: "mdi-view-dashboard");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1002,
                column: "Icon",
                value: "mdi-package-variant-closed");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Tenants",
                keyColumn: "Id",
                keyValue: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"),
                columns: new[] { "Code", "Domain", "Name" },
                values: new object[] { "EMPABC", "abc.tuapp.com", "Empresa ABC" });
        }
    }
}
