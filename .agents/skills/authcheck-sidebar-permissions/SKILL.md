---
name: authcheck-sidebar-permissions
description: >-
  Cómo registrar nuevos menús del sidebar, rutas y permisos de acciones para system-ac
  en AuthCheck.Api (SystemAcSeeder, PermissionTranslations, PermissionRuntimeSeeder) y
  sincronizarlos con el frontend Angular (app.routes.ts, NavService, app.config.ts).
  Úsala cada vez que se agregue una nueva pantalla, ruta o módulo en system-ac.
---

# Registrar Menús y Permisos del Sidebar de System AC en AuthCheck.Api

En `system-ac`, la navegación del menú lateral (`NavService`) y la protección de rutas (`canAccessRoute`) se alimentan dinámicamente de los permisos devueltos por `AuthCheck.Api` al iniciar sesión.

Cuando crees una nueva pantalla o módulo en `front-end/system-ac`, verifica y actualiza siempre estos puntos en `back-end/AuthCheck.Api`:

## 1. Declarar los permisos en `SystemAcSeeder.cs`

Archivo: `back-end/AuthCheck.Api/src/AuthCheck.Infrastructure/Persistence/Seeders/SystemAcSeeder.cs`

1. **Agrega los nuevos IDs al final** de la lista de campos `static readonly int ...Id = NextSystemAcId();` (después del último ID existente).
   - **No insertes nuevos `NextSystemAcId()` en medio de campos existentes**, porque desplazaría los IDs correlativos (`3001`, `3002`, ...) y desalinearía asignaciones de `RolePermission`.
2. Registra el ítem del menú dentro de `GetPermissions()` usando `AddErpData(...)`:
   - `ControlType = "menu-left"` para ítems del menú lateral.
   - `Path = "#"` para grupos padre; `Path = "/ruta-exacta"` para rutas navegables (debe coincidir exactamente con `app.routes.ts`).
   - `Icon`: nombre en kebab-case de Lucide (ej. `"clock"`, `"users"`), verificando que el icono esté registrado en `front-end/system-ac/src/app/app.config.ts` mediante `provideLucideIcons(...)`.
   - `ParentId`: `null` para grupos raíz, o el `*HeaderId` padre para submenús.
   - `Order`: orden numérico dentro de su nivel.
3. Si la pantalla tiene acciones (`nuevo`, `editar`, `eliminar`), agrega los permisos hijos con `CreateAction(NuevoActionId, "modulo", "create" | "edit" | "delete", PadreMenuId, order)`.

## 2. Agregar traducciones en `PermissionTranslations.cs`

Archivo: `back-end/AuthCheck.Api/src/AuthCheck.Infrastructure/Persistence/Seeders/PermissionTranslations.cs`

- Añade cada `KeyName` nuevo (por ejemplo `"inventory_sidebar_label.mi_modulo"`) al diccionario `_translations` con su tupla `(Es, En)`.
- Si falta la clave, `GetTranslations` devolverá el `keyName` crudo en el sidebar.

## 3. Cómo aplica los cambios `PermissionRuntimeSeeder.cs`

Archivo: `back-end/AuthCheck.Api/src/AuthCheck.Infrastructure/Persistence/Seeders/PermissionRuntimeSeeder.cs`

- Al iniciar `AuthCheck.Api`, `PermissionRuntimeSeeder.SeedAsync()` ejecuta un upsert en dos fases (`ParentId = null` y luego asignación de `ParentId`) para todos los permisos de `SystemAcSeeder.GetPermissions()`.
- **Nota sobre roles existentes**: `EnsureInitialAdminForSystemAcAsync` solo corre cuando el tenant `SYSTEMAC` no tiene usuarios aún. Si ya existen usuarios/roles en la base de datos:
  - Los nuevos permisos se crearán en `Permissions`, pero deberán asignarse al rol correspondiente (desde el módulo **Administración -> Roles/Permisos** o limpiando/re-sembrando permisos según tu flujo de base de datos).

## 4. Sincronización en `front-end/system-ac`

- Ruta registrada en `front-end/system-ac/src/app/app.routes.ts` con `canActivate: [canAccessRoute]`, coincidiendo con el `Path` de `SystemAcSeeder`.
- Icono incluido en `provideLucideIcons(...)` dentro de `front-end/system-ac/src/app/app.config.ts`.
- Si la pantalla limita acciones distintas a `['nuevo', 'editar', 'eliminar']`, revisar `DEFAULT_ROUTE_ACTIONS` en `front-end/system-ac/src/app/layout/nav.service.ts`.
