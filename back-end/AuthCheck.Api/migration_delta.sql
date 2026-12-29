START TRANSACTION;
UPDATE auth_check."AspNetRoles" SET "ConcurrencyStamp" = 'ffd2f608-589c-4025-8913-ac75a4ecba30', "Translations" = '{"es":"Empleado","en":"Employee"}'
WHERE "Id" = '40421482-7c0a-4b1b-8059-fadd8902f34e';

UPDATE auth_check."AspNetRoles" SET "ConcurrencyStamp" = '21947eb2-ee84-443a-a25d-d57ac400de96', "Translations" = '{"es":"Administrador","en":"Administrator"}'
WHERE "Id" = 'a18be9c0-aa65-4af8-bd17-00bd9344e575';

UPDATE auth_check."AspNetUsers" SET "ConcurrencyStamp" = '589d418f-891d-4021-974e-a04665dfbfe5'
WHERE "Id" = '20becfd0-80bb-4354-9ed8-62cbc6cc0637';

UPDATE auth_check."AspNetUsers" SET "ConcurrencyStamp" = '8d9bb83a-b477-4cc5-af25-ef80e6956474'
WHERE "Id" = 'a18be9c0-aa65-4af8-bd17-00bd9344e576';

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Inicio","en":"Home"}'
WHERE "Id" = 1;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Inicio","en":"Home"}'
WHERE "Id" = 2;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Empleados","en":"Employees"}'
WHERE "Id" = 3;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Lista de empleados","en":"Employees List"}'
WHERE "Id" = 4;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Datos contractuales y salarios","en":"Contractual \u0026 Salary Data"}'
WHERE "Id" = 5;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Documentos personales","en":"Personal Documents"}'
WHERE "Id" = 6;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Asistencia y tiempos","en":"Attendance \u0026 Times"}'
WHERE "Id" = 7;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Registro de asistencia","en":"Attendance Registration"}'
WHERE "Id" = 8;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Control de turnos y horarios","en":"Shift \u0026 Schedule Control"}'
WHERE "Id" = 9;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Reportes de puntualidad","en":"Punctuality Reports"}'
WHERE "Id" = 10;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Inasistencias e incidencias","en":"Absences \u0026 Incidents"}'
WHERE "Id" = 11;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Horas extras","en":"Overtime"}'
WHERE "Id" = 12;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Vacaciones y permisos","en":"Permissions"}'
WHERE "Id" = 13;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Solicitudes de vacaciones","en":"Vacation Requests"}'
WHERE "Id" = 14;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Aprobaci\u00F3n de vacaciones","en":"Vacation Approval"}'
WHERE "Id" = 15;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Historial de solicitudes","en":"Request History"}'
WHERE "Id" = 16;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Calendario general de ausencias","en":"General Absences Calendar"}'
WHERE "Id" = 17;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"N\u00F3mina","en":"Payroll"}'
WHERE "Id" = 18;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"C\u00E1lculo de n\u00F3mina","en":"Payroll Calculation"}'
WHERE "Id" = 19;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Boletas de pago","en":"Pay Slips"}'
WHERE "Id" = 20;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Configuraci\u00F3n de conceptos","en":"Concept Configuration"}'
WHERE "Id" = 21;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Exportaci\u00F3n contable","en":"Accounting Export"}'
WHERE "Id" = 22;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Historial de pagos","en":"Payment History"}'
WHERE "Id" = 23;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Desempe\u00F1o","en":"Performance"}'
WHERE "Id" = 24;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Evaluaciones de desempe\u00F1o","en":"Performance Evaluations"}'
WHERE "Id" = 25;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Competencias y metas","en":"Competencies \u0026 Goals"}'
WHERE "Id" = 26;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Reportes de resultados","en":"Performance Reports"}'
WHERE "Id" = 27;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Feedback 360","en":"360 Feedback"}'
WHERE "Id" = 28;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Capacitaci\u00F3n","en":"Training"}'
WHERE "Id" = 29;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Plan de capacitaci\u00F3n","en":"Training Plan"}'
WHERE "Id" = 30;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Cursos y talleres","en":"Courses \u0026 Workshops"}'
WHERE "Id" = 31;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Participantes y asistencia","en":"Participants \u0026 Attendance"}'
WHERE "Id" = 32;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Certificados","en":"Certificates"}'
WHERE "Id" = 33;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Reclutamiento","en":"Recruitment"}'
WHERE "Id" = 34;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Publicar vacantes","en":"Post Vacancies"}'
WHERE "Id" = 35;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Gesti\u00F3n de candidatos","en":"Candidate Management"}'
WHERE "Id" = 36;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Etapas del proceso","en":"Process Stages"}'
WHERE "Id" = 37;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Historial de procesos","en":"Process History"}'
WHERE "Id" = 38;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Reportes de selecci\u00F3n","en":"Selection Reports"}'
WHERE "Id" = 39;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Seguridad y cumplimiento","en":"Security \u0026 Compliance"}'
WHERE "Id" = 40;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Control de ex\u00E1menes m\u00E9dicos","en":"Medical Exams Control"}'
WHERE "Id" = 41;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Pol\u00EDticas laborales","en":"Labor Policies"}'
WHERE "Id" = 42;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Checklist de cumplimiento","en":"Compliance Checklist"}'
WHERE "Id" = 43;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Reportes de incidentes","en":"Incident Reports"}'
WHERE "Id" = 44;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Configuraci\u00F3n","en":"Configuration"}'
WHERE "Id" = 45;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Usuarios y roles","en":"Roles"}'
WHERE "Id" = 46;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Estructura organizacional","en":"Organizational Structure"}'
WHERE "Id" = 47;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Cat\u00E1logos","en":"Catalogs"}'
WHERE "Id" = 48;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Par\u00E1metros generales","en":"General Parameters"}'
WHERE "Id" = 49;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Permisos y accesos","en":"Permissions \u0026 Access"}'
WHERE "Id" = 50;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Reportes","en":"Reports"}'
WHERE "Id" = 51;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Reportes personalizados","en":"Reports"}'
WHERE "Id" = 52;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Exportaciones","en":"Exports"}'
WHERE "Id" = 53;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Indicadores de RRHH","en":"HR Indicators"}'
WHERE "Id" = 54;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Soporte","en":"Support"}'
WHERE "Id" = 55;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Centro de ayuda","en":"Help Center"}'
WHERE "Id" = 56;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Contactar soporte","en":"Support"}'
WHERE "Id" = 57;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Manual de usuario","en":"User Manual"}'
WHERE "Id" = 58;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Gesti\u00F3n de contactos","en":"Contact Management"}'
WHERE "Id" = 59;

UPDATE auth_check."Permission" SET "Translations" = '{"es":"Solicitudes de contacto","en":"Contact Requests"}'
WHERE "Id" = 60;

UPDATE auth_check."Permission" SET "Translations" = '{"en":"Dashboard","es":"shared_sidebar_label.dashboard"}'
WHERE "Id" = 1001;

UPDATE auth_check."Permission" SET "Translations" = '{"en":"Inventario","es":"shared_sidebar_label.inventory"}'
WHERE "Id" = 1002;

UPDATE auth_check."Permission" SET "Translations" = '{"en":"Almacenes","es":"shared_sidebar_label.warehouses"}'
WHERE "Id" = 1003;

UPDATE auth_check."Permission" SET "Translations" = '{"en":"Categor\u00EDas","es":"shared_sidebar_label.categories"}'
WHERE "Id" = 1004;

UPDATE auth_check."Permission" SET "Translations" = '{"en":"Subcategor\u00EDas","es":"shared_sidebar_label.subcategories"}'
WHERE "Id" = 1005;

UPDATE auth_check."Permission" SET "Translations" = '{"en":"Marcas","es":"shared_sidebar_label.brands"}'
WHERE "Id" = 1006;

UPDATE auth_check."Permission" SET "Translations" = '{"en":"Unidades SUNAT","es":"shared_sidebar_label.sunat_units"}'
WHERE "Id" = 1007;

UPDATE auth_check."Permission" SET "Translations" = '{"en":"C\u00F3digos UNSPSC","es":"shared_sidebar_label.unspsc_codes"}'
WHERE "Id" = 1008;

UPDATE auth_check."Permission" SET "Translations" = '{"en":"Productos","es":"shared_sidebar_label.products"}'
WHERE "Id" = 1009;

UPDATE auth_check."Permission" SET "Translations" = '{"en":"Pol\u00EDticas de stock","es":"shared_sidebar_label.stock_policies"}'
WHERE "Id" = 1010;

UPDATE auth_check."Permission" SET "Translations" = '{"en":"Stock operativo","es":"shared_sidebar_label.operational_stock"}'
WHERE "Id" = 1011;

UPDATE auth_check."Permission" SET "Translations" = '{"en":"Movimientos inventario","es":"shared_sidebar_label.inventory_movements"}'
WHERE "Id" = 1012;

UPDATE auth_check."Permission" SET "Translations" = '{"en":"Auditor\u00EDa y kardex","es":"shared_sidebar_label.audit_kardex"}'
WHERE "Id" = 1013;

UPDATE auth_check."Permission" SET "Translations" = '{"en":"Administraci\u00F3n","es":"shared_sidebar_label.administration"}'
WHERE "Id" = 1014;

UPDATE auth_check."Permission" SET "Translations" = '{"en":"Usuarios","es":"shared_sidebar_label.users"}'
WHERE "Id" = 1015;

UPDATE auth_check."Permission" SET "Translations" = '{"en":"Roles","es":"shared_sidebar_label.roles"}'
WHERE "Id" = 1016;

UPDATE auth_check."Permission" SET "Translations" = '{"en":"Permisos","es":"shared_sidebar_label.permissions"}'
WHERE "Id" = 1017;

INSERT INTO auth_check."__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20260617093515_AddTranslationsAndRoleKeyNames', '10.0.8');

COMMIT;

