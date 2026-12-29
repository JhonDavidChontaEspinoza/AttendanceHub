namespace AuthCheck.Infrastructure.Persistence.Seeders;

public static class PermissionTranslations
{
    private static readonly Dictionary<string, (string Es, string En)> _translations = new()
    {
        { "inventory_sidebar_label.dashboard", ("Dashboard", "Dashboard") },
            // ===============================
        // SIDEBAR - INVENTARIO
        // ===============================
        { "inventory_sidebar_label.inventory", ("Inventario", "Inventory") },
        { "inventory_sidebar_label.warehouses", ("Almacenes", "Warehouses") },
        { "inventory_sidebar_label.categories", ("Categorías", "Categories") },
        { "inventory_sidebar_label.products", ("Productos", "Products") },
        { "inventory_sidebar_label.supplies_requisition", ("Requisición de insumos", "Supplies Requisition") },
        { "inventory_sidebar_label.inventory_operations", ("Movimientos y Kardex", "Movements and Stock Ledger") },
        { "inventory_sidebar_label.inventory_stock_valued", ("Stock Valorizado", "Stock Valued") },
        
        // ===============================
        // SIDEBAR - MAESTROS
        // ===============================
        { "inventory_sidebar_label.masters", ("Maestros", "Masters") },
        { "inventory_sidebar_label.units_of_measure", ("Unidades de medida", "Units of Measure") },
        { "inventory_sidebar_label.operations", ("Operaciones", "Operations") },
        { "inventory_sidebar_label.food_types", ("Tipos de comida", "Food Types") },
        { "inventory_sidebar_label.movement_types", ("Tipos de movimiento", "Movement Types") },
        { "inventory_sidebar_label.portion_budgets", ("Presupuesto por ración", "Budget per Serving") },        
        { "inventory_sidebar_label.employees", ("Empleados", "Employees") },

        // ===============================
        // SIDEBAR - ASISTENCIA
        // ===============================
        { "inventory_sidebar_label.attendance", ("Asistencia", "Attendance") },
        { "inventory_sidebar_label.attendance_terminal", ("Terminal de Marcación", "Time Clock Terminal") },

        // ===============================
        // SIDEBAR - ADMINISTRACIÓN
        { "inventory_sidebar_label.administration", ("Administración", "Administration") },
        { "inventory_sidebar_label.users", ("Usuarios", "Users") },
        { "inventory_sidebar_label.roles", ("Roles", "Roles") },
        { "inventory_sidebar_label.permissions", ("Permisos", "Permissions") },

    /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        { "shared_sidebar_label.dashboard", ("Dashboard", "Dashboard") },
        { "shared_sidebar_label.inventory", ("Inventario", "Inventory") },
        { "shared_sidebar_label.warehouses", ("Almacenes", "Warehouses") },
        { "shared_sidebar_label.categories", ("Categorías", "Categories") },
        { "shared_sidebar_label.subcategories", ("Subcategorías", "Subcategories") },
        { "shared_sidebar_label.brands", ("Marcas", "Brands") },
        { "shared_sidebar_label.sunat_units", ("Unidades SUNAT", "SUNAT Units") },
        { "shared_sidebar_label.unspsc_codes", ("Códigos UNSPSC", "UNSPSC Codes") },
        { "shared_sidebar_label.products", ("Productos", "Products") },
        { "shared_sidebar_label.stock_policies", ("Políticas de stock", "Stock Policies") },
        { "shared_sidebar_label.operational_stock", ("Stock operativo", "Operational Stock") },
        { "shared_sidebar_label.inventory_movements", ("Movimientos inventario", "Inventory Movements") },
        { "shared_sidebar_label.audit_kardex", ("Auditoría y kardex", "Audit & Kardex") },
        { "shared_sidebar_label.administration", ("Administración", "Administration") },
        { "shared_sidebar_label.users", ("Usuarios", "Users") },
        { "shared_sidebar_label.roles", ("Roles", "Roles") },
        { "shared_sidebar_label.permissions", ("Permisos", "Permissions") },
        { "shared_sidebar_label.home", ("Inicio", "Home") },
        { "shared_sidebar_label.employees", ("Empleados", "Employees") },
        { "shared_sidebar_label.employees_list", ("Lista de empleados", "Employees List") },
        { "shared_sidebar_label.employees_contractual_salary_data", ("Datos contractuales y salarios", "Contractual & Salary Data") },
        { "shared_sidebar_label.employees_personal_documents", ("Documentos personales", "Personal Documents") },
        { "shared_sidebar_label.assists_times", ("Asistencia y tiempos", "Attendance & Times") },
        { "shared_sidebar_label.attendance_registration", ("Registro de asistencia", "Attendance Registration") },
        { "shared_sidebar_label.schedule_shift_control", ("Control de turnos y horarios", "Shift & Schedule Control") },
        { "shared_sidebar_label.punctuality_reports", ("Reportes de puntualidad", "Punctuality Reports") },
        { "shared_sidebar_label.absences_incidents", ("Inasistencias e incidencias", "Absences & Incidents") },
        { "shared_sidebar_label.overtime", ("Horas extras", "Overtime") },
        { "shared_sidebar_label.vacation_permissions", ("Vacaciones y permisos", "Vacations & Permissions") },
        { "shared_sidebar_label.vacation_requests", ("Solicitudes de vacaciones", "Vacation Requests") },
        { "shared_sidebar_label.vacation_approval", ("Aprobación de vacaciones", "Vacation Approval") },
        { "shared_sidebar_label.request_history", ("Historial de solicitudes", "Request History") },
        { "shared_sidebar_label.general_calendar_absences", ("Calendario general de ausencias", "General Absences Calendar") },
        { "shared_sidebar_label.payroll", ("Nómina", "Payroll") },
        { "shared_sidebar_label.payroll_calculation", ("Cálculo de nómina", "Payroll Calculation") },
        { "shared_sidebar_label.pay_slips", ("Boletas de pago", "Pay Slips") },
        { "shared_sidebar_label.concept_configuration", ("Configuración de conceptos", "Concept Configuration") },
        { "shared_sidebar_label.accounting_export", ("Exportación contable", "Accounting Export") },
        { "shared_sidebar_label.payment_history", ("Historial de pagos", "Payment History") },
        { "shared_sidebar_label.performance", ("Desempeño", "Performance") },
        { "shared_sidebar_label.performance_evaluations", ("Evaluaciones de desempeño", "Performance Evaluations") },
        { "shared_sidebar_label.competencies_goals", ("Competencias y metas", "Competencies & Goals") },
        { "shared_sidebar_label.performance_results_reports", ("Reportes de resultados", "Performance Reports") },
        { "shared_sidebar_label.feedback_360", ("Feedback 360", "360 Feedback") },
        { "shared_sidebar_label.training", ("Capacitación", "Training") },
        { "shared_sidebar_label.training_plan", ("Plan de capacitación", "Training Plan") },
        { "shared_sidebar_label.courses_workshops", ("Cursos y talleres", "Courses & Workshops") },
        { "shared_sidebar_label.participants_attendance", ("Participantes y asistencia", "Participants & Attendance") },
        { "shared_sidebar_label.certificates", ("Certificados", "Certificates") },
        { "shared_sidebar_label.recruitment", ("Reclutamiento", "Recruitment") },
        { "shared_sidebar_label.post_vacancies", ("Publicar vacantes", "Post Vacancies") },
        { "shared_sidebar_label.candidate_management", ("Gestión de candidatos", "Candidate Management") },
        { "shared_sidebar_label.process_stages", ("Etapas del proceso", "Process Stages") },
        { "shared_sidebar_label.process_history", ("Historial de procesos", "Process History") },
        { "shared_sidebar_label.selection_reports", ("Reportes de selección", "Selection Reports") },
        { "shared_sidebar_label.security_compliance", ("Seguridad y cumplimiento", "Security & Compliance") },
        { "shared_sidebar_label.medical_exams_control", ("Control de exámenes médicos", "Medical Exams Control") },
        { "shared_sidebar_label.labor_policies", ("Políticas laborales", "Labor Policies") },
        { "shared_sidebar_label.compliance_checklist", ("Checklist de cumplimiento", "Compliance Checklist") },
        { "shared_sidebar_label.incident_reports", ("Reportes de incidentes", "Incident Reports") },
        { "shared_sidebar_label.configuration", ("Configuración", "Configuration") },
        { "shared_sidebar_label.users_roles", ("Usuarios y roles", "Users & Roles") },
        { "shared_sidebar_label.organizational_structure", ("Estructura organizacional", "Organizational Structure") },
        { "shared_sidebar_label.catalogs", ("Catálogos", "Catalogs") },
        { "shared_sidebar_label.general_parameters", ("Parámetros generales", "General Parameters") },
        { "shared_sidebar_label.permissions_access", ("Permisos y accesos", "Permissions & Access") },
        { "shared_sidebar_label.reports", ("Reportes", "Reports") },
        { "shared_sidebar_label.custom_reports", ("Reportes personalizados", "Custom Reports") },
        { "shared_sidebar_label.exports", ("Exportaciones", "Exports") },
        { "shared_sidebar_label.hr_indicators", ("Indicadores de RRHH", "HR Indicators") },
        { "shared_sidebar_label.support", ("Soporte", "Support") },
        { "shared_sidebar_label.help_center", ("Centro de ayuda", "Help Center") },
        { "shared_sidebar_label.contact_support", ("Contactar soporte", "Contact Support") },
        { "shared_sidebar_label.user_manual", ("Manual de usuario", "User Manual") },
        { "shared_sidebar_label.contact_management", ("Gestión de contactos", "Contact Management") },

    };

    public static Dictionary<string, string> GetTranslations(string keyName)
    {
        if (_translations.TryGetValue(keyName, out var t))
        {
            return new Dictionary<string, string>
            {
                { "es", t.Es },
                { "en", t.En }
            };
        }

        return new Dictionary<string, string>
        {
            { "es", keyName },
            { "en", keyName }
        };
    }
}
