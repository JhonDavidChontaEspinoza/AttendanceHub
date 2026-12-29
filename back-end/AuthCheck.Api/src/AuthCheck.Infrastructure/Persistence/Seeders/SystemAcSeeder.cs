using AuthCheck.Domain.Entities;

namespace AuthCheck.Infrastructure.Persistence.Seeders;

public static class SystemAcSeeder
{
    // ===============================
    // IDS
    // ===============================
    private static int _systemAcId = 3000;
    private static int NextSystemAcId() => ++_systemAcId;

    // Dashboard
    static readonly int DashboardId = NextSystemAcId();

    // Inventario
    static readonly int InventoryHeaderId = NextSystemAcId();
    static readonly int WarehousesId = NextSystemAcId();
    static readonly int CategoriesId = NextSystemAcId();
    static readonly int ProductsId = NextSystemAcId();
    static readonly int SuppliesRequisitionId = NextSystemAcId();
    static readonly int InventoryOperationsId = NextSystemAcId();
    static readonly int InventoryStockValuedId = NextSystemAcId();

    // Maestros
    static readonly int MastersHeaderId = NextSystemAcId();
    static readonly int UnitsOfMeasureId = NextSystemAcId();
    static readonly int OperationsId = NextSystemAcId();
    static readonly int FoodTypesId = NextSystemAcId();
    static readonly int MovementTypesId = NextSystemAcId();
    static readonly int PortionBudgetsId = NextSystemAcId();
    static readonly int EmployeesId = NextSystemAcId();

    // Administración
    static readonly int AdministrationHeaderId = NextSystemAcId();
    static readonly int UsersId = NextSystemAcId();
    static readonly int RolesId = NextSystemAcId();
    static readonly int PermissionsId = NextSystemAcId();

    // ===============================
    // ACTION IDS
    // ===============================

    // Almacenes
    static readonly int WarehousesCreateId = NextSystemAcId();
    static readonly int WarehousesEditId = NextSystemAcId();
    static readonly int WarehousesDeleteId = NextSystemAcId();

    // Categorías
    static readonly int CategoriesCreateId = NextSystemAcId();
    static readonly int CategoriesEditId = NextSystemAcId();
    static readonly int CategoriesDeleteId = NextSystemAcId();

    // Productos
    static readonly int ProductsCreateId = NextSystemAcId();
    static readonly int ProductsEditId = NextSystemAcId();
    static readonly int ProductsDeleteId = NextSystemAcId();

    // Requisición de insumos
    static readonly int SuppliesRequisitionCreateId = NextSystemAcId();

    // Unidades de medida
    static readonly int UnitsCreateId = NextSystemAcId();
    static readonly int UnitsEditId = NextSystemAcId();
    static readonly int UnitsDeleteId = NextSystemAcId();

    // Operaciones
    static readonly int OperationsCreateId = NextSystemAcId();
    static readonly int OperationsEditId = NextSystemAcId();
    static readonly int OperationsDeleteId = NextSystemAcId();

    // Presupuesto por ración
    static readonly int PortionBudgetsCreateId = NextSystemAcId();
    static readonly int PortionBudgetsEditId = NextSystemAcId();

    // Empleados
    static readonly int EmployeesCreateId = NextSystemAcId();
    static readonly int EmployeesEditId = NextSystemAcId();
    static readonly int EmployeesDeleteId = NextSystemAcId();

    // Asistencia
    static readonly int AttendanceHeaderId = NextSystemAcId();
    static readonly int AttendanceTerminalId = NextSystemAcId();

    // ===============================
    // GET PERMISSIONS
    // ===============================
    public static List<Permission> GetPermissions()
    {
        var permissions = new List<Permission>();

        void AddErpData(params Permission[] items)
        {
            var tenantId = Guid.Parse("de2f3861-34f9-40b4-ab03-8f2a2830a7ab");
            foreach (var p in items)
            {
                p.TenantId = tenantId;
                PopulateTranslations(p);
                permissions.Add(p);
            }
        }

        // ===============================
        // DASHBOARD
        // ===============================
        AddErpData(
            new Permission
            {
                Id = DashboardId,
                KeyName = "inventory_sidebar_label.dashboard",
                Icon = "layout-dashboard",
                ControlType = "menu-left",
                Path = "/dashboard",
                ParentId = null,
                Order = 1
            }
        );

        // ===============================
        // INVENTARIO
        // ===============================
        AddErpData(
            new Permission
            {
                Id = InventoryHeaderId,
                KeyName = "inventory_sidebar_label.inventory",
                Icon = "boxes",
                ControlType = "menu-left",
                Path = "#",
                ParentId = null,
                Order = 2
            },
            new Permission
            {
                Id = WarehousesId,
                KeyName = "inventory_sidebar_label.warehouses",
                Icon = "warehouse",
                ControlType = "menu-left",
                Path = "/inventario/almacenes",
                ParentId = InventoryHeaderId,
                Order = 1
            },
            new Permission
            {
                Id = CategoriesId,
                KeyName = "inventory_sidebar_label.categories",
                Icon = "tags",
                ControlType = "menu-left",
                Path = "/inventario/categorias",
                ParentId = InventoryHeaderId,
                Order = 2
            },
            new Permission
            {
                Id = ProductsId,
                KeyName = "inventory_sidebar_label.products",
                Icon = "package",
                ControlType = "menu-left",
                Path = "/inventario/productos",
                ParentId = InventoryHeaderId,
                Order = 3
            },
            new Permission
            {
                Id = SuppliesRequisitionId,
                KeyName = "inventory_sidebar_label.supplies_requisition",
                Icon = "clipboard-list",
                ControlType = "menu-left",
                Path = "/inventario/requisicion-insumos",
                ParentId = InventoryHeaderId,
                Order = 4
            },
            new Permission
            {
                Id = InventoryOperationsId,
                KeyName = "inventory_sidebar_label.inventory_operations",
                Icon = "arrow-left-right",
                ControlType = "menu-left",
                Path = "/inventario/operaciones",
                ParentId = InventoryHeaderId,
                Order = 5
            },
             new Permission
             {
                 Id = InventoryStockValuedId,
                 KeyName = "inventory_sidebar_label.inventory_stock_valued",
                 Icon = "coins",
                 ControlType = "menu-left",
                 Path = "/inventario/stock-valorizado",
                 ParentId = InventoryHeaderId,
                 Order = 6
             }

        );

        // ===============================
        // MAESTROS
        // ===============================
        AddErpData(
            new Permission
            {
                Id = MastersHeaderId,
                KeyName = "inventory_sidebar_label.masters",
                Icon = "database",
                ControlType = "menu-left",
                Path = "#",
                ParentId = null,
                Order = 3
            },
            new Permission
            {
                Id = UnitsOfMeasureId,
                KeyName = "inventory_sidebar_label.units_of_measure",
                Icon = "scale",
                ControlType = "menu-left",
                Path = "/maestros/unidades-medida",
                ParentId = MastersHeaderId,
                Order = 1
            },
            new Permission
            {
                Id = OperationsId,
                KeyName = "inventory_sidebar_label.operations",
                Icon = "building-2",
                ControlType = "menu-left",
                Path = "/maestros/operaciones",
                ParentId = MastersHeaderId,
                Order = 2
            },
            new Permission
            {
                Id = FoodTypesId,
                KeyName = "inventory_sidebar_label.food_types",
                Icon = "utensils",
                ControlType = "menu-left",
                Path = "/maestros/tipos-comida",
                ParentId = MastersHeaderId,
                Order = 3
            },
            new Permission
            {
                Id = MovementTypesId,
                KeyName = "inventory_sidebar_label.movement_types",
                Icon = "arrow-up-down",
                ControlType = "menu-left",
                Path = "/maestros/tipos-movimiento",
                ParentId = MastersHeaderId,
                Order = 4
            },
            new Permission
            {
                Id = PortionBudgetsId,
                KeyName = "inventory_sidebar_label.portion_budgets",
                Icon = "coins",
                ControlType = "menu-left",
                Path = "/maestros/presupuestos-racion",
                ParentId = MastersHeaderId,
                Order = 5
            },
            new Permission
            {
                Id = EmployeesId,
                KeyName = "inventory_sidebar_label.employees",
                Icon = "users",
                ControlType = "menu-left",
                Path = "/maestros/empleados",
                ParentId = MastersHeaderId,
                Order = 6
            }

        );

        // ===============================
        // ASISTENCIA
        // ===============================
        AddErpData(
            new Permission
            {
                Id = AttendanceHeaderId,
                KeyName = "inventory_sidebar_label.attendance",
                Icon = "clock",
                ControlType = "menu-left",
                Path = "#",
                ParentId = null,
                Order = 4
            },
            new Permission
            {
                Id = AttendanceTerminalId,
                KeyName = "inventory_sidebar_label.attendance_terminal",
                Icon = "clock",
                ControlType = "menu-left",
                Path = "/asistencia/terminal",
                ParentId = AttendanceHeaderId,
                Order = 1
            }
        );

        // ===============================
        // ADMINISTRACIÓN
        // ===============================
        AddErpData(
           new Permission
           {
               Id = AdministrationHeaderId,
               KeyName = "inventory_sidebar_label.administration",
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
               KeyName = "inventory_sidebar_label.users",
               Icon = null,
               ControlType = "menu-left",
               Path = "/administracion/usuarios",
               ParentId = AdministrationHeaderId,
               Order = 1
           },

           new Permission
           {
               Id = RolesId,
               KeyName = "inventory_sidebar_label.roles",
               Icon = null,
               ControlType = "menu-left",
               Path = "/administracion/roles",
               ParentId = AdministrationHeaderId,
               Order = 2
           },

           new Permission
           {
               Id = PermissionsId,
               KeyName = "inventory_sidebar_label.permissions",
               Icon = null,
               ControlType = "menu-left",
               Path = "/administracion/permisos",
               ParentId = AdministrationHeaderId,
               Order = 3
           }
         );

        // ===============================
        // ACCIONES: ALMACENES
        // ===============================
        AddErpData(
            CreateAction(WarehousesCreateId, "warehouses", "create", WarehousesId, 1),
            CreateAction(WarehousesEditId, "warehouses", "edit", WarehousesId, 2),
            CreateAction(WarehousesDeleteId, "warehouses", "delete", WarehousesId, 3)
        );

        // ===============================
        // ACCIONES: CATEGORÍAS
        // ===============================
        AddErpData(
            CreateAction(CategoriesCreateId, "categories", "create", CategoriesId, 1),
            CreateAction(CategoriesEditId, "categories", "edit", CategoriesId, 2),
            CreateAction(CategoriesDeleteId, "categories", "delete", CategoriesId, 3)
        );

        // ===============================
        // ACCIONES: PRODUCTOS
        // ===============================
        AddErpData(
            CreateAction(ProductsCreateId, "products", "create", ProductsId, 1),
            CreateAction(ProductsEditId, "products", "edit", ProductsId, 2),
            CreateAction(ProductsDeleteId, "products", "delete", ProductsId, 3)
        );

        // ===============================
        // ACCIONES: REQUISICIÓN
        // ===============================
        AddErpData(
            CreateAction(SuppliesRequisitionCreateId, "supplies_requisition", "create", SuppliesRequisitionId, 1)
        );

        // ===============================
        // ACCIONES: UNIDADES DE MEDIDA
        // ===============================
        AddErpData(
            CreateAction(UnitsCreateId, "units_of_measure", "create", UnitsOfMeasureId, 1),
            CreateAction(UnitsEditId, "units_of_measure", "edit", UnitsOfMeasureId, 2),
            CreateAction(UnitsDeleteId, "units_of_measure", "delete", UnitsOfMeasureId, 3)
        );

        // ===============================
        // ACCIONES: OPERACIONES
        // ===============================
        AddErpData(
            CreateAction(OperationsCreateId, "operations", "create", OperationsId, 1),
            CreateAction(OperationsEditId, "operations", "edit", OperationsId, 2),
            CreateAction(OperationsDeleteId, "operations", "delete", OperationsId, 3)
        );

        // ===============================
        // ACCIONES: PRESUPUESTOS
        // ===============================
        AddErpData(
            CreateAction(PortionBudgetsCreateId, "portion_budgets", "create", PortionBudgetsId, 1),
            CreateAction(PortionBudgetsEditId, "portion_budgets", "edit", PortionBudgetsId, 2)
        );

        // ===============================
        // ACCIONES: EMPLEADOS
        // ===============================
        AddErpData(
            CreateAction(EmployeesCreateId, "employees", "create", EmployeesId, 1),
            CreateAction(EmployeesEditId, "employees", "edit", EmployeesId, 2),
            CreateAction(EmployeesDeleteId, "employees", "delete", EmployeesId, 3)
        );

        return permissions;
    }

    // ===============================
    // ACTION FACTORY
    // ===============================
    private static Permission CreateAction(
        int id,
        string module,
        string action,
        int parentId,
        int order)
    {
        return new Permission
        {
            Id = id,
            KeyName = $"inventory_permissions.{module}.{action}",
            Icon = null,
            ControlType = "action",
            Path = "#",
            ParentId = parentId,
            Order = order
        };
    }

    private static void PopulateTranslations(Permission p)
    {
        p.Translations = PermissionTranslations.GetTranslations(p.KeyName);
    }
}
