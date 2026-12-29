using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AuthCheck.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddData02 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

            migrationBuilder.InsertData(
                schema: "auth_check",
                table: "Permission",
                columns: new[] { "Id", "ControlType", "Icon", "KeyName", "Order", "ParentId", "Path" },
                values: new object[,]
                {
                    { 1001, "menu-left", "mdi-view-dashboard", "shared_sidebar_label.dashboard", 1, null, "/dashboard" },
                    { 1002, "menu-left", "mdi-package-variant-closed", "shared_sidebar_label.inventory", 2, null, "#" },
                    { 1014, "menu-left", "mdi-cog", "shared_sidebar_label.administration", 3, null, "#" },
                    { 1003, "menu-left", null, "shared_sidebar_label.warehouses", 1, 1002, "/inventario/almacenes" },
                    { 1004, "menu-left", null, "shared_sidebar_label.categories", 2, 1002, "/inventario/categorias" },
                    { 1005, "menu-left", null, "shared_sidebar_label.subcategories", 3, 1002, "/inventario/subcategorias" },
                    { 1006, "menu-left", null, "shared_sidebar_label.brands", 4, 1002, "/inventario/marcas" },
                    { 1007, "menu-left", null, "shared_sidebar_label.sunat_units", 5, 1002, "/inventario/unidades-sunat" },
                    { 1008, "menu-left", null, "shared_sidebar_label.unspsc_codes", 6, 1002, "/inventario/unspsc-codes" },
                    { 1009, "menu-left", null, "shared_sidebar_label.products", 7, 1002, "/inventario/productos" },
                    { 1010, "menu-left", null, "shared_sidebar_label.stock_policies", 8, 1002, "/inventario/politicas-stock" },
                    { 1011, "menu-left", null, "shared_sidebar_label.operational_stock", 9, 1002, "/inventario/stock-operativo" },
                    { 1012, "menu-left", null, "shared_sidebar_label.inventory_movements", 10, 1002, "/inventario/movimientos" },
                    { 1013, "menu-left", null, "shared_sidebar_label.audit_kardex", 11, 1002, "/inventario/auditoria-kardex" },
                    { 1015, "menu-left", null, "shared_sidebar_label.users", 1, 1014, "/administracion/usuarios" },
                    { 1016, "menu-left", null, "shared_sidebar_label.roles", 2, 1014, "/administracion/roles" },
                    { 1017, "menu-left", null, "shared_sidebar_label.permissions", 3, 1014, "/administracion/permisos" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1001);

            migrationBuilder.DeleteData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1003);

            migrationBuilder.DeleteData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1004);

            migrationBuilder.DeleteData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1005);

            migrationBuilder.DeleteData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1006);

            migrationBuilder.DeleteData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1007);

            migrationBuilder.DeleteData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1008);

            migrationBuilder.DeleteData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1009);

            migrationBuilder.DeleteData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1010);

            migrationBuilder.DeleteData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1011);

            migrationBuilder.DeleteData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1012);

            migrationBuilder.DeleteData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1013);

            migrationBuilder.DeleteData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1015);

            migrationBuilder.DeleteData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1016);

            migrationBuilder.DeleteData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1017);

            migrationBuilder.DeleteData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1002);

            migrationBuilder.DeleteData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1014);

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "20becfd0-80bb-4354-9ed8-62cbc6cc0637",
                column: "ConcurrencyStamp",
                value: "f58ba00f-3167-4599-9e6c-fe27bb6147f8");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e576",
                column: "ConcurrencyStamp",
                value: "71e21699-7df3-4008-afee-eddaf83cd50a");
        }
    }
}
