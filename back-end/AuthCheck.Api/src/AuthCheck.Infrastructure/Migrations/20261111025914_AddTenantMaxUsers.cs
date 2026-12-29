using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthCheck.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantMaxUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaxUsers",
                schema: "auth_check",
                table: "Tenants",
                type: "integer",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "40421482-7c0a-4b1b-8059-fadd8902f34e",
                columns: new[] { "ConcurrencyStamp", "Translations" },
                values: new object[] { "0cc7057b-f5aa-4029-b001-eed26c125cde", new Dictionary<string, string> { ["es"] = "Empleado", ["en"] = "Employee" } });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e575",
                columns: new[] { "ConcurrencyStamp", "Translations" },
                values: new object[] { "ef408de2-9f4a-4399-be17-e6b58acaa030", new Dictionary<string, string> { ["es"] = "Administrador", ["en"] = "Administrator" } });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "20becfd0-80bb-4354-9ed8-62cbc6cc0637",
                column: "ConcurrencyStamp",
                value: "3cb31911-0127-4343-8067-fcad3d462b98");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e576",
                column: "ConcurrencyStamp",
                value: "cc327ac9-9aee-4f3c-9faa-7043686c44ee");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Tenants",
                keyColumn: "Id",
                keyValue: new Guid("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11"),
                column: "MaxUsers",
                value: 3);

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Tenants",
                keyColumn: "Id",
                keyValue: new Guid("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22"),
                column: "MaxUsers",
                value: 3);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxUsers",
                schema: "auth_check",
                table: "Tenants");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "40421482-7c0a-4b1b-8059-fadd8902f34e",
                columns: new[] { "ConcurrencyStamp", "Translations" },
                values: new object[] { "6e3f4295-1e88-4b4b-ab8d-80b171a1cb57", new Dictionary<string, string> { ["es"] = "Empleado", ["en"] = "Employee" } });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e575",
                columns: new[] { "ConcurrencyStamp", "Translations" },
                values: new object[] { "881870c8-c328-40ea-a497-d15c0314cacc", new Dictionary<string, string> { ["es"] = "Administrador", ["en"] = "Administrator" } });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "20becfd0-80bb-4354-9ed8-62cbc6cc0637",
                column: "ConcurrencyStamp",
                value: "d11d68a0-d8ca-42e5-87dc-d6940fea9841");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e576",
                column: "ConcurrencyStamp",
                value: "a05fa116-0cf1-4875-a279-b67aecb89eb2");
        }
    }
}
