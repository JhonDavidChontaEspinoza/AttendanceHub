using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AuthCheck.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "auth_check");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                schema: "auth_check",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                schema: "auth_check",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Permission",
                schema: "auth_check",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    KeyName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Icon = table.Column<string>(type: "text", nullable: true),
                    ControlType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Path = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    ParentId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permission", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Permission_Permission_ParentId",
                        column: x => x.ParentId,
                        principalSchema: "auth_check",
                        principalTable: "Permission",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                schema: "auth_check",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "auth_check",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                schema: "auth_check",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "auth_check",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                schema: "auth_check",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "auth_check",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                schema: "auth_check",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "auth_check",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "auth_check",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                schema: "auth_check",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalSchema: "auth_check",
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                schema: "auth_check",
                columns: table => new
                {
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    PermissionId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => new { x.RoleId, x.PermissionId });
                    table.ForeignKey(
                        name: "FK_RolePermissions_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalSchema: "auth_check",
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permission_PermissionId",
                        column: x => x.PermissionId,
                        principalSchema: "auth_check",
                        principalTable: "Permission",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "auth_check",
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "40421482-7c0a-4b1b-8059-fadd8902f34e", null, "Employee", "EMPLOYEE" },
                    { "a18be9c0-aa65-4af8-bd17-00bd9344e575", null, "Admin", "ADMIN" }
                });

            migrationBuilder.InsertData(
                schema: "auth_check",
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "20becfd0-80bb-4354-9ed8-62cbc6cc0637", 0, "9dbc0562-892b-40ae-8ef5-8fcafb131bb3", "pepe@authcheck.com", true, false, null, "PEPE@AUTHCHECK.COM", "PGONZALES", "AQAAAAIAAYagAAAAENJqs4ayom3YUrz2i681mq7VJKxzPOCOt46BbJoBBWk3WNP7AMjew1fKdGgHtvgarw==", null, false, "a18be9c0-aa65-4af8-bd17-00bd9344e577", false, "pgonzales" },
                    { "a18be9c0-aa65-4af8-bd17-00bd9344e576", 0, "57974e2c-12ff-4a91-be76-7606f761c965", "admin@authcheck.com", true, false, null, "ADMIN@AUTHCHECK.COM", "ADMIN", "AQAAAAIAAYagAAAAENJqs4ayom3YUrz2i681mq7VJKxzPOCOt46BbJoBBWk3WNP7AMjew1fKdGgHtvgarw==", null, false, "a18be9c0-aa65-4af8-bd17-00bd9344e577", false, "admin" }
                });

            migrationBuilder.InsertData(
                schema: "auth_check",
                table: "Permission",
                columns: new[] { "Id", "ControlType", "Icon", "KeyName", "Order", "ParentId", "Path" },
                values: new object[,]
                {
                    { 1, "menu-left", "zenith-icon-home", "shared_sidebar_label.home", 1, null, "/admin-dashboard" },
                    { 2, "menu-left", "zenith-icon-home", "shared_sidebar_label.home", 2, null, "/employee-dashboard" },
                    { 3, "menu-left", "zenith-icon-person", "shared_sidebar_label.employees", 3, null, "#" },
                    { 7, "menu-left", "mdi-alarm", "shared_sidebar_label.assists_times", 4, null, "#" },
                    { 13, "menu-left", "mdi-palm-tree", "shared_sidebar_label.vacation_permissions", 5, null, "#" },
                    { 18, "menu-left", "mdi-cash-multiple", "shared_sidebar_label.payroll", 6, null, "#" },
                    { 24, "menu-left", "mdi-trending-up", "shared_sidebar_label.performance", 7, null, "#" },
                    { 29, "menu-left", "mdi-book-open", "shared_sidebar_label.training", 8, null, "#" },
                    { 34, "menu-left", "mdi-account-tie", "shared_sidebar_label.recruitment", 9, null, "#" },
                    { 40, "menu-left", "mdi-shield", "shared_sidebar_label.security_compliance", 10, null, "#" },
                    { 45, "menu-left", "mdi-cog-outline", "shared_sidebar_label.configuration", 11, null, "#" },
                    { 51, "menu-left", "mdi-chart-bar", "shared_sidebar_label.reports", 12, null, "#" },
                    { 55, "menu-left", "mdi-help-circle-outline", "shared_sidebar_label.support", 13, null, "#" }
                });

            migrationBuilder.InsertData(
                schema: "auth_check",
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "40421482-7c0a-4b1b-8059-fadd8902f34e", "20becfd0-80bb-4354-9ed8-62cbc6cc0637" },
                    { "a18be9c0-aa65-4af8-bd17-00bd9344e575", "a18be9c0-aa65-4af8-bd17-00bd9344e576" }
                });

            migrationBuilder.InsertData(
                schema: "auth_check",
                table: "Permission",
                columns: new[] { "Id", "ControlType", "Icon", "KeyName", "Order", "ParentId", "Path" },
                values: new object[,]
                {
                    { 4, "menu-left", null, "shared_sidebar_label.employees_list", 4, 3, "/employees" },
                    { 5, "menu-left", null, "shared_sidebar_label.employees_contractual_salary_data", 5, 3, "/employees/contractual-salary" },
                    { 6, "menu-left", null, "shared_sidebar_label.employees_personal_documents", 6, 3, "/employees/personal-documents" },
                    { 8, "menu-left", null, "shared_sidebar_label.attendance_registration", 8, 7, "/assists/registration" },
                    { 9, "menu-left", null, "shared_sidebar_label.schedule_shift_control", 9, 7, "/assists/schedules" },
                    { 10, "menu-left", null, "shared_sidebar_label.punctuality_reports", 10, 7, "/assists/punctuality-reports" },
                    { 11, "menu-left", null, "shared_sidebar_label.absences_incidents", 11, 7, "/assists/incidents" },
                    { 12, "menu-left", null, "shared_sidebar_label.overtime", 12, 7, "/assists/overtime" },
                    { 14, "menu-left", null, "shared_sidebar_label.vacation_requests", 2, 13, "/vacations/request" },
                    { 15, "menu-left", null, "shared_sidebar_label.vacation_approval", 3, 13, "/vacations/approval" },
                    { 16, "menu-left", null, "shared_sidebar_label.request_history", 4, 13, "/vacations/request-history" },
                    { 17, "menu-left", null, "shared_sidebar_label.general_calendar_absences", 5, 13, "/vacations/general-calendar-absences" },
                    { 19, "menu-left", "mdi-receipt-text", "shared_sidebar_label.payroll_calculation", 19, 18, "/payroll/calculate" },
                    { 20, "menu-left", null, "shared_sidebar_label.pay_slips", 20, 18, "/payroll/slips" },
                    { 21, "menu-left", null, "shared_sidebar_label.concept_configuration", 21, 18, "/payroll/concepts" },
                    { 22, "menu-left", null, "shared_sidebar_label.accounting_export", 22, 18, "/payroll/export" },
                    { 23, "menu-left", null, "shared_sidebar_label.payment_history", 23, 18, "/payroll/history" },
                    { 25, "menu-left", null, "shared_sidebar_label.performance_evaluations", 25, 24, "/performance/evaluations" },
                    { 26, "menu-left", null, "shared_sidebar_label.competencies_goals", 26, 24, "/performance/goals" },
                    { 27, "menu-left", null, "shared_sidebar_label.performance_results_reports", 27, 24, "/performance/reports" },
                    { 28, "menu-left", null, "shared_sidebar_label.feedback_360", 28, 24, "/performance/feedback-360" },
                    { 30, "menu-left", null, "shared_sidebar_label.training_plan", 30, 29, "/training/plan" },
                    { 31, "menu-left", null, "shared_sidebar_label.courses_workshops", 31, 29, "/training/courses" },
                    { 32, "menu-left", null, "shared_sidebar_label.participants_attendance", 32, 29, "/training/participants" },
                    { 33, "menu-left", null, "shared_sidebar_label.certificates", 33, 29, "/training/certificates" },
                    { 35, "menu-left", null, "shared_sidebar_label.post_vacancies", 35, 34, "/recruitment/vacancies" },
                    { 36, "menu-left", null, "shared_sidebar_label.candidate_management", 36, 34, "/recruitment/candidates" },
                    { 37, "menu-left", null, "shared_sidebar_label.process_stages", 37, 34, "/recruitment/stages" },
                    { 38, "menu-left", null, "shared_sidebar_label.process_history", 38, 34, "/recruitment/history" },
                    { 39, "menu-left", null, "shared_sidebar_label.selection_reports", 39, 34, "/recruitment/reports" },
                    { 41, "menu-left", null, "shared_sidebar_label.medical_exams_control", 41, 40, "/security/medical-exams" },
                    { 42, "menu-left", null, "shared_sidebar_label.labor_policies", 42, 40, "/security/policies" },
                    { 43, "menu-left", null, "shared_sidebar_label.compliance_checklist", 43, 40, "/security/checklist" },
                    { 44, "menu-left", null, "shared_sidebar_label.incident_reports", 44, 40, "/security/incidents" },
                    { 46, "menu-left", null, "shared_sidebar_label.users_roles", 46, 45, "/configuration/users" },
                    { 47, "menu-left", null, "shared_sidebar_label.organizational_structure", 47, 45, "/configuration/structure" },
                    { 48, "menu-left", null, "shared_sidebar_label.catalogs", 48, 45, "/configuration/catalogs" },
                    { 49, "menu-left", null, "shared_sidebar_label.general_parameters", 49, 45, "/configuration/parameters" },
                    { 50, "menu-left", null, "shared_sidebar_label.permissions_access", 50, 45, "/configuration/permissions" },
                    { 52, "menu-left", null, "shared_sidebar_label.custom_reports", 52, 51, "/reports/custom" },
                    { 53, "menu-left", null, "shared_sidebar_label.exports", 53, 51, "/reports/exports" },
                    { 54, "menu-left", null, "shared_sidebar_label.hr_indicators", 54, 51, "/reports/kpi" },
                    { 56, "menu-left", null, "shared_sidebar_label.help_center", 56, 55, "/support/help-center" },
                    { 57, "menu-left", null, "shared_sidebar_label.contact_support", 57, 55, "/support/contact" },
                    { 58, "menu-left", null, "shared_sidebar_label.user_manual", 58, 55, "/support/manual" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                schema: "auth_check",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                schema: "auth_check",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                schema: "auth_check",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                schema: "auth_check",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                schema: "auth_check",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                schema: "auth_check",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                schema: "auth_check",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Permission_ParentId",
                schema: "auth_check",
                table: "Permission",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                schema: "auth_check",
                table: "RolePermissions",
                column: "PermissionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims",
                schema: "auth_check");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims",
                schema: "auth_check");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins",
                schema: "auth_check");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles",
                schema: "auth_check");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens",
                schema: "auth_check");

            migrationBuilder.DropTable(
                name: "RolePermissions",
                schema: "auth_check");

            migrationBuilder.DropTable(
                name: "AspNetUsers",
                schema: "auth_check");

            migrationBuilder.DropTable(
                name: "AspNetRoles",
                schema: "auth_check");

            migrationBuilder.DropTable(
                name: "Permission",
                schema: "auth_check");
        }
    }
}
