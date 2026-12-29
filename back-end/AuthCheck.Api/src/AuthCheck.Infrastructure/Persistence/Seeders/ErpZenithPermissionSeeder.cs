using AuthCheck.Domain.Entities;

namespace AuthCheck.Infrastructure.Persistence.Seeders;

public static class ErpZenithPermissionSeeder
{
    // ===============================
    // IDS
    // ===============================
    private static int _erpZenithPermissionId = 2000;
    private static int NextErpZenithPermissionId() => ++_erpZenithPermissionId;

    static readonly int AdminHomePageId = NextErpZenithPermissionId();
    static readonly int EmployeeHomePageId = NextErpZenithPermissionId();
    static readonly int EmployeesHeaderId = NextErpZenithPermissionId();
    static readonly int EmployeesListPageId = NextErpZenithPermissionId();
    static readonly int EmployeesContractualSalaryDataPageId = NextErpZenithPermissionId();
    static readonly int EmployeesPersonalDocumentsPageId = NextErpZenithPermissionId();


    static readonly int VacationsAndPermissionsHeaderId = NextErpZenithPermissionId();
    static readonly int VacationRequests = NextErpZenithPermissionId();
    static readonly int VacationApproval = NextErpZenithPermissionId();
    static readonly int RequestHistory = NextErpZenithPermissionId();
    static readonly int GeneralCalendarAbsences = NextErpZenithPermissionId();

    // --- IDs para Asistencias y Tiempos ---
    static readonly int AssistsTimesHeaderId = NextErpZenithPermissionId();
    static readonly int AttendanceRegistrationId = NextErpZenithPermissionId();
    static readonly int ScheduleShiftControlId = NextErpZenithPermissionId();
    static readonly int PunctualityReportsId = NextErpZenithPermissionId();
    static readonly int AbsencesIncidentsId = NextErpZenithPermissionId();
    static readonly int OvertimeId = NextErpZenithPermissionId();

    // --- IDs para Nómina / Remuneraciones ---
    static readonly int PayrollHeaderId = NextErpZenithPermissionId();
    static readonly int PayrollCalculationId = NextErpZenithPermissionId();
    static readonly int PaySlipsId = NextErpZenithPermissionId();
    static readonly int ConceptConfigurationId = NextErpZenithPermissionId();
    static readonly int AccountingExportId = NextErpZenithPermissionId();
    static readonly int PaymentHistoryId = NextErpZenithPermissionId();

    // --- IDs para Evaluaciones y Desempeño ---
    static readonly int PerformanceHeaderId = NextErpZenithPermissionId();
    static readonly int PerformanceEvaluationsId = NextErpZenithPermissionId();
    static readonly int CompetenciesAndGoalsId = NextErpZenithPermissionId();
    static readonly int ResultsAndReportsId = NextErpZenithPermissionId();
    static readonly int Feedback360Id = NextErpZenithPermissionId();

    // --- IDs para Capacitación ---
    static readonly int TrainingHeaderId = NextErpZenithPermissionId();
    static readonly int TrainingPlanId = NextErpZenithPermissionId();
    static readonly int CoursesAndWorkshopsId = NextErpZenithPermissionId();
    static readonly int ParticipantsAndAttendanceId = NextErpZenithPermissionId();
    static readonly int CertificatesId = NextErpZenithPermissionId();

    // --- IDs para Reclutamiento y Selección ---
    static readonly int RecruitmentHeaderId = NextErpZenithPermissionId();
    static readonly int PostVacanciesId = NextErpZenithPermissionId();
    static readonly int CandidateManagementId = NextErpZenithPermissionId();
    static readonly int ProcessStagesId = NextErpZenithPermissionId();
    static readonly int ProcessHistoryId = NextErpZenithPermissionId();
    static readonly int SelectionReportsId = NextErpZenithPermissionId();

    // --- IDs para Seguridad y Cumplimiento ---
    static readonly int SecurityAndComplianceHeaderId = NextErpZenithPermissionId();
    static readonly int MedicalExamsControlId = NextErpZenithPermissionId();
    static readonly int LaborPoliciesId = NextErpZenithPermissionId();
    static readonly int ComplianceChecklistId = NextErpZenithPermissionId();
    static readonly int IncidentReportsId = NextErpZenithPermissionId();

    // --- IDs para Configuración ---
    static readonly int ConfigurationHeaderId = NextErpZenithPermissionId();
    static readonly int UsersAndRolesId = NextErpZenithPermissionId();
    static readonly int OrganizationalStructureId = NextErpZenithPermissionId();
    static readonly int CatalogsId = NextErpZenithPermissionId();
    static readonly int GeneralParametersId = NextErpZenithPermissionId();
    static readonly int PermissionsAndAccessId = NextErpZenithPermissionId();

    // --- IDs para Reportes ---
    static readonly int ReportsHeaderId = NextErpZenithPermissionId();
    static readonly int CustomReportsId = NextErpZenithPermissionId();
    static readonly int ExportsId = NextErpZenithPermissionId();
    static readonly int HrIndicatorsId = NextErpZenithPermissionId();

    // --- IDs para Soporte / Ayuda ---
    static readonly int SupportHeaderId = NextErpZenithPermissionId();
    static readonly int HelpCenterId = NextErpZenithPermissionId();
    static readonly int ContactSupportId = NextErpZenithPermissionId();
    static readonly int UserManualId = NextErpZenithPermissionId();

    // --- ID para Gestión de Contactos ---
    static readonly int ContactManagementId = NextErpZenithPermissionId();
    static readonly int ContactRequestsId = NextErpZenithPermissionId();

    public static List<Permission> GetPermissions()
    {
        var permissions = new List<Permission>();

        void AddErpData(params Permission[] items)
        {
            var tenantId = Guid.Parse("4f2c9f8d-1c7f-4f8d-9f23-8e3c4b2f7a11");
            foreach (var p in items)
            {
                p.TenantId = tenantId;
                PopulateTranslations(p);
                permissions.Add(p);
            }
        }

        // --- Sembrar datos iniciales para la tabla Permissions ---
        AddErpData(
            new Permission { Id = AdminHomePageId, KeyName = "shared_sidebar_label.home", Icon = "zenith-icon-home", ControlType = "menu-left", Path = "/admin-dashboard", ParentId = null, Order = AdminHomePageId },
            new Permission { Id = EmployeeHomePageId, KeyName = "shared_sidebar_label.home", Icon = "zenith-icon-home", ControlType = "menu-left", Path = "/employee-dashboard", ParentId = null, Order = EmployeeHomePageId },
            new Permission { Id = EmployeesHeaderId, KeyName = "shared_sidebar_label.employees", Icon = "zenith-icon-person", ControlType = "menu-left", Path = "#", ParentId = null, Order = EmployeesHeaderId },
            new Permission { Id = EmployeesListPageId, KeyName = "shared_sidebar_label.employees_list", Icon = null, ControlType = "menu-left", Path = "/employees", ParentId = EmployeesHeaderId, Order = 4 },
            new Permission { Id = EmployeesContractualSalaryDataPageId, KeyName = "shared_sidebar_label.employees_contractual_salary_data", Icon = null, ControlType = "menu-left", Path = "/employees/contractual-salary", ParentId = EmployeesHeaderId, Order = 5 },
            new Permission { Id = EmployeesPersonalDocumentsPageId, KeyName = "shared_sidebar_label.employees_personal_documents", Icon = null, ControlType = "menu-left", Path = "/employees/personal-documents", ParentId = EmployeesHeaderId, Order = 6 }
        );

        //  Asistencias y Tiempos
        AddErpData(
            // --- Asistencias y Tiempos ---
            new Permission { Id = AssistsTimesHeaderId, KeyName = "shared_sidebar_label.assists_times", Icon = "mdi-alarm", ControlType = "menu-left", Path = "#", ParentId = null, Order = EmployeesListPageId },
            new Permission { Id = AttendanceRegistrationId, KeyName = "shared_sidebar_label.attendance_registration", Icon = null, ControlType = "menu-left", Path = "/assists/registration", ParentId = AssistsTimesHeaderId, Order = 8 },
            new Permission { Id = ScheduleShiftControlId, KeyName = "shared_sidebar_label.schedule_shift_control", Icon = null, ControlType = "menu-left", Path = "/assists/schedules", ParentId = AssistsTimesHeaderId, Order = 9 },
            new Permission { Id = PunctualityReportsId, KeyName = "shared_sidebar_label.punctuality_reports", Icon = null, ControlType = "menu-left", Path = "/assists/punctuality-reports", ParentId = AssistsTimesHeaderId, Order = 10 },
            new Permission { Id = AbsencesIncidentsId, KeyName = "shared_sidebar_label.absences_incidents", Icon = null, ControlType = "menu-left", Path = "/assists/incidents", ParentId = AssistsTimesHeaderId, Order = 11 },
            new Permission { Id = OvertimeId, KeyName = "shared_sidebar_label.overtime", Icon = null, ControlType = "menu-left", Path = "/assists/overtime", ParentId = AssistsTimesHeaderId, Order = 12 }
        );

        //  Vacaciones y Permisos
        AddErpData(
            new Permission { Id = VacationsAndPermissionsHeaderId, KeyName = "shared_sidebar_label.vacation_permissions", Icon = "mdi-palm-tree", ControlType = "menu-left", Path = "#", ParentId = null, Order = EmployeesContractualSalaryDataPageId },
            new Permission { Id = VacationRequests, KeyName = "shared_sidebar_label.vacation_requests", Icon = null, ControlType = "menu-left", Path = "/vacations/request", ParentId = VacationsAndPermissionsHeaderId, Order = 2 },
            new Permission { Id = VacationApproval, KeyName = "shared_sidebar_label.vacation_approval", Icon = null, ControlType = "menu-left", Path = "/vacations/approval", ParentId = VacationsAndPermissionsHeaderId, Order = 3 },
            new Permission { Id = RequestHistory, KeyName = "shared_sidebar_label.request_history", Icon = null, ControlType = "menu-left", Path = "/vacations/request-history", ParentId = VacationsAndPermissionsHeaderId, Order = 4 },
            new Permission { Id = GeneralCalendarAbsences, KeyName = "shared_sidebar_label.general_calendar_absences", Icon = null, ControlType = "menu-left", Path = "/vacations/general-calendar-absences", ParentId = VacationsAndPermissionsHeaderId, Order = 5 }
        );

        AddErpData(
        // --- Nómina / Remuneraciones ---
            new Permission { Id = PayrollHeaderId, KeyName = "shared_sidebar_label.payroll", Icon = "mdi-cash-multiple", ControlType = "menu-left", Path = "#", ParentId = null, Order = EmployeesPersonalDocumentsPageId },
            new Permission { Id = PayrollCalculationId, KeyName = "shared_sidebar_label.payroll_calculation", Icon = "mdi-receipt-text", ControlType = "menu-left", Path = "/payroll/calculate", ParentId = PayrollHeaderId, Order = 19 },
            new Permission { Id = PaySlipsId, KeyName = "shared_sidebar_label.pay_slips", Icon = null, ControlType = "menu-left", Path = "/payroll/slips", ParentId = PayrollHeaderId, Order = 20 },
            new Permission { Id = ConceptConfigurationId, KeyName = "shared_sidebar_label.concept_configuration", Icon = null, ControlType = "menu-left", Path = "/payroll/concepts", ParentId = PayrollHeaderId, Order = 21 },
            new Permission { Id = AccountingExportId, KeyName = "shared_sidebar_label.accounting_export", Icon = null, ControlType = "menu-left", Path = "/payroll/export", ParentId = PayrollHeaderId, Order = 22 },
            new Permission { Id = PaymentHistoryId, KeyName = "shared_sidebar_label.payment_history", Icon = null, ControlType = "menu-left", Path = "/payroll/history", ParentId = PayrollHeaderId, Order = 23 }
            );

        AddErpData(
            // --- Evaluaciones y Desempeño ---
            new Permission { Id = PerformanceHeaderId, KeyName = "shared_sidebar_label.performance", Icon = "mdi-trending-up", ControlType = "menu-left", Path = "#", ParentId = null, Order = 24 },
            new Permission { Id = PerformanceEvaluationsId, KeyName = "shared_sidebar_label.performance_evaluations", Icon = null, ControlType = "menu-left", Path = "/performance/evaluations", ParentId = PerformanceHeaderId, Order = 25 },
            new Permission { Id = CompetenciesAndGoalsId, KeyName = "shared_sidebar_label.competencies_goals", Icon = null, ControlType = "menu-left", Path = "/performance/goals", ParentId = PerformanceHeaderId, Order = 26 },
            new Permission { Id = ResultsAndReportsId, KeyName = "shared_sidebar_label.performance_results_reports", Icon = null, ControlType = "menu-left", Path = "/performance/reports", ParentId = PerformanceHeaderId, Order = 27 },
            new Permission { Id = Feedback360Id, KeyName = "shared_sidebar_label.feedback_360", Icon = null, ControlType = "menu-left", Path = "/performance/feedback-360", ParentId = PerformanceHeaderId, Order = 28 }
        );

        AddErpData(
            // --- Capacitación ---
            new Permission { Id = TrainingHeaderId, KeyName = "shared_sidebar_label.training", Icon = "mdi-book-open", ControlType = "menu-left", Path = "#", ParentId = null, Order = 29 },
            new Permission { Id = TrainingPlanId, KeyName = "shared_sidebar_label.training_plan", Icon = null, ControlType = "menu-left", Path = "/training/plan", ParentId = TrainingHeaderId, Order = 30 },
            new Permission { Id = CoursesAndWorkshopsId, KeyName = "shared_sidebar_label.courses_workshops", Icon = null, ControlType = "menu-left", Path = "/training/courses", ParentId = TrainingHeaderId, Order = 31 },
            new Permission { Id = ParticipantsAndAttendanceId, KeyName = "shared_sidebar_label.participants_attendance", Icon = null, ControlType = "menu-left", Path = "/training/participants", ParentId = TrainingHeaderId, Order = 32 },
            new Permission { Id = CertificatesId, KeyName = "shared_sidebar_label.certificates", Icon = null, ControlType = "menu-left", Path = "/training/certificates", ParentId = TrainingHeaderId, Order = 33 }
        );

        AddErpData(
            // --- Reclutamiento y Selección ---
            new Permission { Id = RecruitmentHeaderId, KeyName = "shared_sidebar_label.recruitment", Icon = "mdi-account-tie", ControlType = "menu-left", Path = "#", ParentId = null, Order = 34 },
            new Permission { Id = PostVacanciesId, KeyName = "shared_sidebar_label.post_vacancies", Icon = null, ControlType = "menu-left", Path = "/recruitment/vacancies", ParentId = RecruitmentHeaderId, Order = 35 },
            new Permission { Id = CandidateManagementId, KeyName = "shared_sidebar_label.candidate_management", Icon = null, ControlType = "menu-left", Path = "/recruitment/candidates", ParentId = RecruitmentHeaderId, Order = 36 },
            new Permission { Id = ProcessStagesId, KeyName = "shared_sidebar_label.process_stages", Icon = null, ControlType = "menu-left", Path = "/recruitment/stages", ParentId = RecruitmentHeaderId, Order = 37 },
            new Permission { Id = ProcessHistoryId, KeyName = "shared_sidebar_label.process_history", Icon = null, ControlType = "menu-left", Path = "/recruitment/history", ParentId = RecruitmentHeaderId, Order = 38 },
            new Permission { Id = SelectionReportsId, KeyName = "shared_sidebar_label.selection_reports", Icon = null, ControlType = "menu-left", Path = "/recruitment/reports", ParentId = RecruitmentHeaderId, Order = 39 }
        );

        AddErpData(
            // --- Seguridad y Cumplimiento ---
            new Permission { Id = SecurityAndComplianceHeaderId, KeyName = "shared_sidebar_label.security_compliance", Icon = "mdi-shield", ControlType = "menu-left", Path = "#", ParentId = null, Order = 40 },
            new Permission { Id = MedicalExamsControlId, KeyName = "shared_sidebar_label.medical_exams_control", Icon = null, ControlType = "menu-left", Path = "/security/medical-exams", ParentId = SecurityAndComplianceHeaderId, Order = 41 },
            new Permission { Id = LaborPoliciesId, KeyName = "shared_sidebar_label.labor_policies", Icon = null, ControlType = "menu-left", Path = "/security/policies", ParentId = SecurityAndComplianceHeaderId, Order = 42 },
            new Permission { Id = ComplianceChecklistId, KeyName = "shared_sidebar_label.compliance_checklist", Icon = null, ControlType = "menu-left", Path = "/security/checklist", ParentId = SecurityAndComplianceHeaderId, Order = 43 },
            new Permission { Id = IncidentReportsId, KeyName = "shared_sidebar_label.incident_reports", Icon = null, ControlType = "menu-left", Path = "/security/incidents", ParentId = SecurityAndComplianceHeaderId, Order = 44 }
        );

        AddErpData(
            // --- Configuración ---
            new Permission { Id = ConfigurationHeaderId, KeyName = "shared_sidebar_label.configuration", Icon = "mdi-cog-outline", ControlType = "menu-left", Path = "#", ParentId = null, Order = 45 },
            new Permission { Id = UsersAndRolesId, KeyName = "shared_sidebar_label.users_roles", Icon = null, ControlType = "menu-left", Path = "/configuration/users", ParentId = ConfigurationHeaderId, Order = 46 },
            new Permission { Id = OrganizationalStructureId, KeyName = "shared_sidebar_label.organizational_structure", Icon = null, ControlType = "menu-left", Path = "/configuration/structure", ParentId = ConfigurationHeaderId, Order = 47 },
            new Permission { Id = CatalogsId, KeyName = "shared_sidebar_label.catalogs", Icon = null, ControlType = "menu-left", Path = "/configuration/catalogs", ParentId = ConfigurationHeaderId, Order = 48 },
            new Permission { Id = GeneralParametersId, KeyName = "shared_sidebar_label.general_parameters", Icon = null, ControlType = "menu-left", Path = "/configuration/parameters", ParentId = ConfigurationHeaderId, Order = 49 },
            new Permission { Id = PermissionsAndAccessId, KeyName = "shared_sidebar_label.permissions_access", Icon = null, ControlType = "menu-left", Path = "/configuration/permissions", ParentId = ConfigurationHeaderId, Order = 50 }
        );

        AddErpData(
        // --- Reportes ---
             new Permission { Id = ReportsHeaderId, KeyName = "shared_sidebar_label.reports", Icon = "mdi-chart-bar", ControlType = "menu-left", Path = "#", ParentId = null, Order = 51 },
             new Permission { Id = CustomReportsId, KeyName = "shared_sidebar_label.custom_reports", Icon = null, ControlType = "menu-left", Path = "/reports/custom", ParentId = ReportsHeaderId, Order = 52 },
             new Permission { Id = ExportsId, KeyName = "shared_sidebar_label.exports", Icon = null, ControlType = "menu-left", Path = "/reports/exports", ParentId = ReportsHeaderId, Order = 53 },
             new Permission { Id = HrIndicatorsId, KeyName = "shared_sidebar_label.hr_indicators", Icon = null, ControlType = "menu-left", Path = "/reports/kpi", ParentId = ReportsHeaderId, Order = 54 }
        );

        AddErpData(
            // --- Soporte / Ayuda ---
            new Permission { Id = SupportHeaderId, KeyName = "shared_sidebar_label.support", Icon = "mdi-help-circle-outline", ControlType = "menu-left", Path = "#", ParentId = null, Order = VacationsAndPermissionsHeaderId },
            new Permission { Id = HelpCenterId, KeyName = "shared_sidebar_label.help_center", Icon = null, ControlType = "menu-left", Path = "/support/help-center", ParentId = SupportHeaderId, Order = 56 },
            new Permission { Id = ContactSupportId, KeyName = "shared_sidebar_label.contact_support", Icon = null, ControlType = "menu-left", Path = "/support/contact", ParentId = SupportHeaderId, Order = 57 },
            new Permission { Id = UserManualId, KeyName = "shared_sidebar_label.user_manual", Icon = null, ControlType = "menu-left", Path = "/support/manual", ParentId = SupportHeaderId, Order = 58 }
        );

        AddErpData(
            new Permission { Id = ContactManagementId, KeyName = "shared_sidebar_label.contact_management", Icon = "mdi-account-multiple", ControlType = "menu-left", Path = "#", ParentId = null, Order = VacationRequests },
            new Permission { Id = ContactRequestsId, KeyName = "shared_sidebar_label.contact_requests", Icon = null, ControlType = "menu-left", Path = "/contact-management/contact-request", ParentId = ContactManagementId, Order = 59 }
        );

        return permissions;
    }

    private static void PopulateTranslations(Permission p)
    {
        p.Translations = PermissionTranslations.GetTranslations(p.KeyName);
    }
}
