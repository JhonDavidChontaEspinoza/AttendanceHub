using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthCheck.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedTranslationsAndRoleKeyNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "40421482-7c0a-4b1b-8059-fadd8902f34e",
                columns: new[] { "ConcurrencyStamp", "Translations" },
                values: new object[] { "9797b789-64ae-46ff-b2bb-b8c5c5f505bf", new Dictionary<string, string> { ["es"] = "Empleado", ["en"] = "Employee" } });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e575",
                columns: new[] { "ConcurrencyStamp", "Translations" },
                values: new object[] { "9c0a343a-b2b0-4738-aad6-2fddb5eb5ca6", new Dictionary<string, string> { ["es"] = "Administrador", ["en"] = "Administrator" } });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "20becfd0-80bb-4354-9ed8-62cbc6cc0637",
                column: "ConcurrencyStamp",
                value: "0b5fe311-b221-4e7a-8f7a-12599bcdf826");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e576",
                column: "ConcurrencyStamp",
                value: "7fc4d1f9-6307-40cc-8be2-c6ecbd920fc0");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Inicio", ["en"] = "Home" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 2,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Inicio", ["en"] = "Home" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 3,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Empleados", ["en"] = "Employees" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 4,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Lista de empleados", ["en"] = "Employees List" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 5,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Datos contractuales y salarios", ["en"] = "Contractual & Salary Data" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 6,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Documentos personales", ["en"] = "Personal Documents" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 7,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Asistencia y tiempos", ["en"] = "Attendance & Times" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 8,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Registro de asistencia", ["en"] = "Attendance Registration" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 9,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Control de turnos y horarios", ["en"] = "Shift & Schedule Control" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 10,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Reportes de puntualidad", ["en"] = "Punctuality Reports" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 11,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Inasistencias e incidencias", ["en"] = "Absences & Incidents" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 12,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Horas extras", ["en"] = "Overtime" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 13,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Vacaciones y permisos", ["en"] = "Permissions" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 14,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Solicitudes de vacaciones", ["en"] = "Vacation Requests" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 15,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Aprobación de vacaciones", ["en"] = "Vacation Approval" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 16,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Historial de solicitudes", ["en"] = "Request History" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 17,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Calendario general de ausencias", ["en"] = "General Absences Calendar" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 18,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Nómina", ["en"] = "Payroll" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 19,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Cálculo de nómina", ["en"] = "Payroll Calculation" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 20,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Boletas de pago", ["en"] = "Pay Slips" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 21,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Configuración de conceptos", ["en"] = "Concept Configuration" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 22,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Exportación contable", ["en"] = "Accounting Export" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 23,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Historial de pagos", ["en"] = "Payment History" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 24,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Desempeño", ["en"] = "Performance" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 25,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Evaluaciones de desempeño", ["en"] = "Performance Evaluations" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 26,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Competencias y metas", ["en"] = "Competencies & Goals" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 27,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Reportes de resultados", ["en"] = "Performance Reports" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 28,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Feedback 360", ["en"] = "360 Feedback" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 29,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Capacitación", ["en"] = "Training" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 30,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Plan de capacitación", ["en"] = "Training Plan" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 31,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Cursos y talleres", ["en"] = "Courses & Workshops" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 32,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Participantes y asistencia", ["en"] = "Participants & Attendance" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 33,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Certificados", ["en"] = "Certificates" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 34,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Reclutamiento", ["en"] = "Recruitment" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 35,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Publicar vacantes", ["en"] = "Post Vacancies" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 36,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Gestión de candidatos", ["en"] = "Candidate Management" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 37,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Etapas del proceso", ["en"] = "Process Stages" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 38,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Historial de procesos", ["en"] = "Process History" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 39,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Reportes de selección", ["en"] = "Selection Reports" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 40,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Seguridad y cumplimiento", ["en"] = "Security & Compliance" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 41,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Control de exámenes médicos", ["en"] = "Medical Exams Control" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 42,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Políticas laborales", ["en"] = "Labor Policies" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 43,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Checklist de cumplimiento", ["en"] = "Compliance Checklist" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 44,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Reportes de incidentes", ["en"] = "Incident Reports" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 45,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Configuración", ["en"] = "Configuration" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 46,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Usuarios y roles", ["en"] = "Roles" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 47,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Estructura organizacional", ["en"] = "Organizational Structure" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 48,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Catálogos", ["en"] = "Catalogs" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 49,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Parámetros generales", ["en"] = "General Parameters" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 50,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Permisos y accesos", ["en"] = "Permissions & Access" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 51,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Reportes", ["en"] = "Reports" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 52,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Reportes personalizados", ["en"] = "Reports" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 53,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Exportaciones", ["en"] = "Exports" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 54,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Indicadores de RRHH", ["en"] = "HR Indicators" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 55,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Soporte", ["en"] = "Support" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 56,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Centro de ayuda", ["en"] = "Help Center" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 57,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Contactar soporte", ["en"] = "Support" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 58,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Manual de usuario", ["en"] = "User Manual" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 59,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Gestión de contactos", ["en"] = "Contact Management" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 60,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Solicitudes de contacto", ["en"] = "Contact Requests" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1001,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Dashboard", ["es"] = "shared_sidebar_label.dashboard" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1002,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Inventario", ["es"] = "shared_sidebar_label.inventory" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1003,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Almacenes", ["es"] = "shared_sidebar_label.warehouses" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1004,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Categorías", ["es"] = "shared_sidebar_label.categories" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1005,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Subcategorías", ["es"] = "shared_sidebar_label.subcategories" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1006,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Marcas", ["es"] = "shared_sidebar_label.brands" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1007,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Unidades SUNAT", ["es"] = "shared_sidebar_label.sunat_units" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1008,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Códigos UNSPSC", ["es"] = "shared_sidebar_label.unspsc_codes" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1009,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Productos", ["es"] = "shared_sidebar_label.products" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1010,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Políticas de stock", ["es"] = "shared_sidebar_label.stock_policies" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1011,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Stock operativo", ["es"] = "shared_sidebar_label.operational_stock" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1012,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Movimientos inventario", ["es"] = "shared_sidebar_label.inventory_movements" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1013,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Auditoría y kardex", ["es"] = "shared_sidebar_label.audit_kardex" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1014,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Administración", ["es"] = "shared_sidebar_label.administration" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1015,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Usuarios", ["es"] = "shared_sidebar_label.users" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1016,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Roles", ["es"] = "shared_sidebar_label.roles" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1017,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Permisos", ["es"] = "shared_sidebar_label.permissions" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "40421482-7c0a-4b1b-8059-fadd8902f34e",
                columns: new[] { "ConcurrencyStamp", "Translations" },
                values: new object[] { "d2ef5ad3-3f3a-49c1-846f-21a43a88f59f", new Dictionary<string, string> { ["es"] = "Empleado", ["en"] = "Employee" } });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e575",
                columns: new[] { "ConcurrencyStamp", "Translations" },
                values: new object[] { "82b741c5-b647-4224-b80a-d6a655589c03", new Dictionary<string, string> { ["es"] = "Administrador", ["en"] = "Administrator" } });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "20becfd0-80bb-4354-9ed8-62cbc6cc0637",
                column: "ConcurrencyStamp",
                value: "a044e44d-a03e-494a-a428-f0e53906c405");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a18be9c0-aa65-4af8-bd17-00bd9344e576",
                column: "ConcurrencyStamp",
                value: "6b845c3b-c066-4839-83cd-ead478521c82");

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Inicio", ["en"] = "Home" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 2,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Inicio", ["en"] = "Home" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 3,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Empleados", ["en"] = "Employees" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 4,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Lista de empleados", ["en"] = "Employees List" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 5,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Datos contractuales y salarios", ["en"] = "Contractual & Salary Data" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 6,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Documentos personales", ["en"] = "Personal Documents" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 7,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Asistencia y tiempos", ["en"] = "Attendance & Times" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 8,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Registro de asistencia", ["en"] = "Attendance Registration" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 9,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Control de turnos y horarios", ["en"] = "Shift & Schedule Control" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 10,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Reportes de puntualidad", ["en"] = "Punctuality Reports" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 11,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Inasistencias e incidencias", ["en"] = "Absences & Incidents" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 12,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Horas extras", ["en"] = "Overtime" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 13,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Vacaciones y permisos", ["en"] = "Permissions" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 14,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Solicitudes de vacaciones", ["en"] = "Vacation Requests" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 15,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Aprobación de vacaciones", ["en"] = "Vacation Approval" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 16,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Historial de solicitudes", ["en"] = "Request History" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 17,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Calendario general de ausencias", ["en"] = "General Absences Calendar" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 18,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Nómina", ["en"] = "Payroll" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 19,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Cálculo de nómina", ["en"] = "Payroll Calculation" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 20,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Boletas de pago", ["en"] = "Pay Slips" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 21,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Configuración de conceptos", ["en"] = "Concept Configuration" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 22,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Exportación contable", ["en"] = "Accounting Export" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 23,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Historial de pagos", ["en"] = "Payment History" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 24,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Desempeño", ["en"] = "Performance" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 25,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Evaluaciones de desempeño", ["en"] = "Performance Evaluations" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 26,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Competencias y metas", ["en"] = "Competencies & Goals" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 27,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Reportes de resultados", ["en"] = "Performance Reports" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 28,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Feedback 360", ["en"] = "360 Feedback" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 29,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Capacitación", ["en"] = "Training" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 30,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Plan de capacitación", ["en"] = "Training Plan" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 31,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Cursos y talleres", ["en"] = "Courses & Workshops" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 32,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Participantes y asistencia", ["en"] = "Participants & Attendance" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 33,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Certificados", ["en"] = "Certificates" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 34,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Reclutamiento", ["en"] = "Recruitment" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 35,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Publicar vacantes", ["en"] = "Post Vacancies" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 36,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Gestión de candidatos", ["en"] = "Candidate Management" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 37,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Etapas del proceso", ["en"] = "Process Stages" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 38,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Historial de procesos", ["en"] = "Process History" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 39,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Reportes de selección", ["en"] = "Selection Reports" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 40,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Seguridad y cumplimiento", ["en"] = "Security & Compliance" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 41,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Control de exámenes médicos", ["en"] = "Medical Exams Control" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 42,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Políticas laborales", ["en"] = "Labor Policies" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 43,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Checklist de cumplimiento", ["en"] = "Compliance Checklist" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 44,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Reportes de incidentes", ["en"] = "Incident Reports" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 45,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Configuración", ["en"] = "Configuration" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 46,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Usuarios y roles", ["en"] = "Roles" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 47,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Estructura organizacional", ["en"] = "Organizational Structure" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 48,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Catálogos", ["en"] = "Catalogs" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 49,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Parámetros generales", ["en"] = "General Parameters" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 50,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Permisos y accesos", ["en"] = "Permissions & Access" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 51,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Reportes", ["en"] = "Reports" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 52,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Reportes personalizados", ["en"] = "Reports" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 53,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Exportaciones", ["en"] = "Exports" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 54,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Indicadores de RRHH", ["en"] = "HR Indicators" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 55,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Soporte", ["en"] = "Support" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 56,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Centro de ayuda", ["en"] = "Help Center" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 57,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Contactar soporte", ["en"] = "Support" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 58,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Manual de usuario", ["en"] = "User Manual" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 59,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Gestión de contactos", ["en"] = "Contact Management" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 60,
                column: "Translations",
                value: new Dictionary<string, string> { ["es"] = "Solicitudes de contacto", ["en"] = "Contact Requests" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1001,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Dashboard", ["es"] = "shared_sidebar_label.dashboard" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1002,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Inventario", ["es"] = "shared_sidebar_label.inventory" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1003,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Almacenes", ["es"] = "shared_sidebar_label.warehouses" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1004,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Categorías", ["es"] = "shared_sidebar_label.categories" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1005,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Subcategorías", ["es"] = "shared_sidebar_label.subcategories" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1006,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Marcas", ["es"] = "shared_sidebar_label.brands" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1007,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Unidades SUNAT", ["es"] = "shared_sidebar_label.sunat_units" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1008,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Códigos UNSPSC", ["es"] = "shared_sidebar_label.unspsc_codes" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1009,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Productos", ["es"] = "shared_sidebar_label.products" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1010,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Políticas de stock", ["es"] = "shared_sidebar_label.stock_policies" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1011,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Stock operativo", ["es"] = "shared_sidebar_label.operational_stock" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1012,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Movimientos inventario", ["es"] = "shared_sidebar_label.inventory_movements" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1013,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Auditoría y kardex", ["es"] = "shared_sidebar_label.audit_kardex" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1014,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Administración", ["es"] = "shared_sidebar_label.administration" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1015,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Usuarios", ["es"] = "shared_sidebar_label.users" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1016,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Roles", ["es"] = "shared_sidebar_label.roles" });

            migrationBuilder.UpdateData(
                schema: "auth_check",
                table: "Permission",
                keyColumn: "Id",
                keyValue: 1017,
                column: "Translations",
                value: new Dictionary<string, string> { ["en"] = "Permisos", ["es"] = "shared_sidebar_label.permissions" });
        }
    }
}
