using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthCheck.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTranslationsAndRoleKeyNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Dictionary<string, string>>(
                name: "Translations",
                schema: "auth_check",
                table: "Permission",
                type: "jsonb",
                nullable: false,
                defaultValueSql: "'{}'::jsonb");

            migrationBuilder.AddColumn<string>(
                name: "KeyName",
                schema: "auth_check",
                table: "AspNetRoles",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Dictionary<string, string>>(
                name: "Translations",
                schema: "auth_check",
                table: "AspNetRoles",
                type: "jsonb",
                nullable: false,
                defaultValueSql: "'{}'::jsonb");

            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
            
                    }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Translations",
                schema: "auth_check",
                table: "Permission");

            migrationBuilder.DropColumn(
                name: "KeyName",
                schema: "auth_check",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "Translations",
                schema: "auth_check",
                table: "AspNetRoles");

            
            
            
                    }
    }
}
