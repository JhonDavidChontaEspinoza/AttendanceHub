using AuthCheck.Domain.Entities;

namespace AuthCheck.Infrastructure.Persistence.Seeders;

public static class InventoryZenithPermissionSeeder
{
    #region SeedInventoryZenith
    // ===============================
    // IDS
    // ===============================
    private static int _inventoryPermissionId = 1000;
    private static int NextInventoryPermissionId() => ++_inventoryPermissionId;

    static readonly int DashboardId = NextInventoryPermissionId();

    // INVENTARIO
    static readonly int InventoryHeaderId = NextInventoryPermissionId();
    static readonly int WarehousesId = NextInventoryPermissionId();
    static readonly int CategoriesId = NextInventoryPermissionId();
    static readonly int SubcategoriesId = NextInventoryPermissionId();
    static readonly int BrandsId = NextInventoryPermissionId();
    static readonly int SunatUnitsId = NextInventoryPermissionId();
    static readonly int UnspscCodesId = NextInventoryPermissionId();
    static readonly int ProductsId = NextInventoryPermissionId();
    static readonly int StockPoliciesId = NextInventoryPermissionId();
    static readonly int OperationalStockId = NextInventoryPermissionId();
    static readonly int InventoryMovementsId = NextInventoryPermissionId();
    static readonly int AuditKardexId = NextInventoryPermissionId();

    // ADMINISTRACIÓN
    static readonly int AdministrationHeaderId = NextInventoryPermissionId();
    static readonly int UsersId = NextInventoryPermissionId();
    static readonly int RolesId = NextInventoryPermissionId();
    static readonly int PermissionsId = NextInventoryPermissionId();


    public static List<Permission> GetPermissions()
    {
        var permissions = new List<Permission>();

        void AddInventoryData(params Permission[] items)
        {
            var tenantId = Guid.Parse("7a1d5b3c-9e44-42d7-a7f1-2d8f6c9e5b22");
            foreach (var p in items)
            {
                p.TenantId = tenantId;
                PopulateTranslations(p);
                permissions.Add(p);
            }
        }

        AddInventoryData(

            // ===============================
            // DASHBOARD
            // ===============================
            new Permission
            {
                Id = DashboardId,
                KeyName = "shared_sidebar_label.dashboard",
                Icon = "LayoutDashboard",
                ControlType = "menu-left",
                Path = "/dashboard",
                ParentId = null,
                Order = 1
            },

            // ===============================
            // INVENTARIO HEADER
            // ===============================
            new Permission
            {
                Id = InventoryHeaderId,
                KeyName = "shared_sidebar_label.inventory",
                Icon = "package",
                ControlType = "menu-left",
                Path = "#",
                ParentId = null,
                Order = 2
            },

            // INVENTARIO ITEMS
            new Permission
            {
                Id = WarehousesId,
                KeyName = "shared_sidebar_label.warehouses",
                Icon = null,
                ControlType = "menu-left",
                Path = "/inventario/almacenes",
                ParentId = InventoryHeaderId,
                Order = 1
            },

            new Permission
            {
                Id = CategoriesId,
                KeyName = "shared_sidebar_label.categories",
                Icon = null,
                ControlType = "menu-left",
                Path = "/inventario/categorias",
                ParentId = InventoryHeaderId,
                Order = 2
            },

            new Permission
            {
                Id = SubcategoriesId,
                KeyName = "shared_sidebar_label.subcategories",
                Icon = null,
                ControlType = "menu-left",
                Path = "/inventario/subcategorias",
                ParentId = InventoryHeaderId,
                Order = 3
            },

            new Permission
            {
                Id = BrandsId,
                KeyName = "shared_sidebar_label.brands",
                Icon = null,
                ControlType = "menu-left",
                Path = "/inventario/marcas",
                ParentId = InventoryHeaderId,
                Order = 4
            },

            new Permission
            {
                Id = SunatUnitsId,
                KeyName = "shared_sidebar_label.sunat_units",
                Icon = null,
                ControlType = "menu-left",
                Path = "/inventario/unidades-sunat",
                ParentId = InventoryHeaderId,
                Order = 5
            },

            new Permission
            {
                Id = UnspscCodesId,
                KeyName = "shared_sidebar_label.unspsc_codes",
                Icon = null,
                ControlType = "menu-left",
                Path = "/inventario/unspsc-codes",
                ParentId = InventoryHeaderId,
                Order = 6
            },

            new Permission
            {
                Id = ProductsId,
                KeyName = "shared_sidebar_label.products",
                Icon = null,
                ControlType = "menu-left",
                Path = "/inventario/productos",
                ParentId = InventoryHeaderId,
                Order = 7
            },

            new Permission
            {
                Id = StockPoliciesId,
                KeyName = "shared_sidebar_label.stock_policies",
                Icon = null,
                ControlType = "menu-left",
                Path = "/inventario/politicas-stock",
                ParentId = InventoryHeaderId,
                Order = 8
            },

            new Permission
            {
                Id = OperationalStockId,
                KeyName = "shared_sidebar_label.operational_stock",
                Icon = null,
                ControlType = "menu-left",
                Path = "/inventario/stock-operativo",
                ParentId = InventoryHeaderId,
                Order = 9
            },

            new Permission
            {
                Id = InventoryMovementsId,
                KeyName = "shared_sidebar_label.inventory_movements",
                Icon = null,
                ControlType = "menu-left",
                Path = "/inventario/movimientos",
                ParentId = InventoryHeaderId,
                Order = 10
            },

            new Permission
            {
                Id = AuditKardexId,
                KeyName = "shared_sidebar_label.audit_kardex",
                Icon = null,
                ControlType = "menu-left",
                Path = "/inventario/auditoria-kardex",
                ParentId = InventoryHeaderId,
                Order = 11
            },

            // ===============================
            // ADMINISTRACIÓN HEADER
            // ===============================
            new Permission
            {
                Id = AdministrationHeaderId,
                KeyName = "shared_sidebar_label.administration",
                Icon = "users",
                ControlType = "menu-left",
                Path = "#",
                ParentId = null,
                Order = 3
            },

            // ADMINISTRACIÓN ITEMS
            new Permission
            {
                Id = UsersId,
                KeyName = "shared_sidebar_label.users",
                Icon = null,
                ControlType = "menu-left",
                Path = "/administracion/usuarios",
                ParentId = AdministrationHeaderId,
                Order = 1
            },

            new Permission
            {
                Id = RolesId,
                KeyName = "shared_sidebar_label.roles",
                Icon = null,
                ControlType = "menu-left",
                Path = "/administracion/roles",
                ParentId = AdministrationHeaderId,
                Order = 2
            },

            new Permission
            {
                Id = PermissionsId,
                KeyName = "shared_sidebar_label.permissions",
                Icon = null,
                ControlType = "menu-left",
                Path = "/administracion/permisos",
                ParentId = AdministrationHeaderId,
                Order = 3
            }
        );

        return permissions;
    }

    private static void PopulateTranslations(Permission p)
    {
        p.Translations = PermissionTranslations.GetTranslations(p.KeyName);
    }
    #endregion
}
