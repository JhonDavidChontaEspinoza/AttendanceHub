\# Proyecto de Autenticación y Autorización - AuthCheck



Este repositorio contiene el backend para el servicio de autenticación `AuthCheck`, construido con .NET 9 y siguiendo principios de Arquitectura Limpia. Utiliza ASP.NET Core Identity para gestionar usuarios, roles y la seguridad general de la aplicación.



La solución está dividida en las siguientes capas:



\-   `AuthCheck.Api`: Expone los endpoints de la API REST.

\-   `AuthCheck.Application`: Contiene la lógica de negocio y los casos de uso.

\-   `AuthCheck.Domain`: Alberga las entidades y objetos de valor del dominio.

\-   `AuthCheck.Infrastructure`: Se encarga de la persistencia, servicios externos y otras implementaciones técnicas.



\## Esquema de la Base de Datos de ASP.NET Core Identity 🗂️



El sistema utiliza las tablas creadas y gestionadas por ASP.NET Core Identity. Comprender el propósito de cada una es fundamental para trabajar con la autenticación y autorización del proyecto.



---



\### `AspNetUsers`



Esta es la tabla principal del sistema de identidad.



\-   \*\*Propósito\*\*: Almacena la información de cada cuenta de usuario registrada en la aplicación.

\-   \*\*Columnas clave\*\*:

&nbsp;   -   `Id`: El identificador único para cada usuario (PK).

&nbsp;   -   `UserName`: El nombre de usuario.

&nbsp;   -   `NormalizedUserName`: El nombre de usuario en mayúsculas, usado para búsquedas insensibles a mayúsculas y minúsculas.

&nbsp;   -   `Email` y `NormalizedEmail`: El correo electrónico y su versión normalizada.

&nbsp;   -   `PasswordHash`: El hash de la contraseña del usuario. Nunca se almacena la contraseña en texto plano.

&nbsp;   -   `PhoneNumber`: El número de teléfono del usuario.

&nbsp;   -   `EmailConfirmed` / `PhoneNumberConfirmed`: Banderas que indican si el correo o el teléfono han sido verificados.

&nbsp;   -   `TwoFactorEnabled`: Indica si el usuario tiene habilitada la autenticación de dos factores.



---



\### `AspNetRoles`



Esta tabla define los roles que se pueden asignar a los usuarios para agrupar permisos.



\-   \*\*Propósito\*\*: Almacena los roles disponibles en la aplicación, como "Administrador", "Moderador" o "Usuario".

\-   \*\*Columnas clave\*\*:

&nbsp;   -   `Id`: El identificador único para el rol (PK).

&nbsp;   -   `Name`: El nombre del rol (ej. "Admin").

&nbsp;   -   `NormalizedName`: El nombre del rol normalizado para búsquedas.



---



\### `AspNetUserRoles`



Esta es una tabla de unión (o tabla pivote) que gestiona la relación de muchos a muchos entre usuarios y roles.



\-   \*\*Propósito\*\*: Asigna roles a los usuarios. Una fila en esta tabla significa que un usuario específico tiene un rol específico.

\-   \*\*Columnas clave\*\*:

&nbsp;   -   `UserId`: La clave foránea que apunta a la tabla `AspNetUsers`.

&nbsp;   -   `RoleId`: La clave foránea que apunta a la tabla `AspNetRoles`.



---



\### `AspNetUserLogins`



Esta tabla permite la federación de identidades, es decir, iniciar sesión con proveedores externos.



\-   \*\*Propósito\*\*: Vincular una cuenta de usuario local con un proveedor de inicio de sesión externo como \*\*Google, Facebook, Microsoft, etc.\*\*.

\-   \*\*Cómo funciona\*\*: Cuando un usuario inicia sesión con Google por primera vez, se crea un registro aquí que asocia su ID de usuario de Google con su ID de usuario local.

\-   \*\*Columnas clave\*\*:

&nbsp;   -   `LoginProvider`: El nombre del proveedor externo (ej. "Google").

&nbsp;   -   `ProviderKey`: El identificador único del usuario \*para ese proveedor\*.

&nbsp;   -   `UserId`: La clave foránea que apunta al usuario en `AspNetUsers`.



---



\### `AspNetUserTokens`



Almacena tokens de corta duración y de un solo uso para operaciones específicas. \*\*No se utiliza para guardar tokens de sesión JWT.\*\*



\-   \*\*Propósito\*\*: Guardar tokens generados para acciones como \*\*restablecimiento de contraseña\*\*, \*\*confirmación de correo electrónico\*\* o códigos de autenticación de dos factores.

\-   \*\*Cómo funciona\*\*: Cuando un usuario solicita restablecer su contraseña, Identity genera un token, lo guarda aquí y lo envía por correo. Al usarlo, el sistema lo valida contra esta tabla y luego lo invalida.

\-   \*\*Columnas clave\*\*:

&nbsp;   -   `UserId`: El usuario al que pertenece el token.

&nbsp;   -   `LoginProvider`: El emisor del token.

&nbsp;   -   `Name`: El propósito del token (ej. `PasswordResetToken`).

&nbsp;   -   `Value`: El valor del token en sí.



---



\### `AspNetUserClaims` y `AspNetRoleClaims`



Estas tablas permiten añadir información adicional y granular (claims) a usuarios o roles.



\-   \*\*Propósito\*\*: Almacenar piezas de información o "declaraciones" sobre un usuario o un rol. Un claim es un par clave-valor (ej. `TipoDeUsuario`, `Premium`). Es una forma de añadir atributos sin modificar la tabla `AspNetUsers`.

\-   \*\*`AspNetUserClaims`\*\*: Asigna un claim directamente a un usuario específico. Por ejemplo, `UserId: 123` tiene el claim `Departamento: Ventas`.

\-   \*\*`AspNetRoleClaims`\*\*: Asigna un claim a un rol entero. Todos los usuarios con ese rol heredarán el claim. Por ejemplo, el rol "Moderador" tiene el claim `Permiso: BorrarComentarios`.

\-   \*\*Columnas clave\*\*:

-   `ClaimType`: El nombre o tipo del claim.
-   `ClaimValue`: El valor del claim.
-   `UserId` / `RoleId`: La clave foránea al usuario o rol correspondiente.

---

## Registro de Menús del Sidebar y Permisos (System AC)

Los ítems del menú lateral y permisos por ruta de `system-ac` se gestionan desde `AuthCheck.Api`:

1. **`SystemAcSeeder.cs`** (`src/AuthCheck.Infrastructure/Persistence/Seeders/SystemAcSeeder.cs`):
   - Declarar los nuevos IDs **al final** de los campos `NextSystemAcId()` para no desplazar los IDs existentes.
   - Registrar los ítems `ControlType = "menu-left"` con su `Path` exacto (igual al de `app.routes.ts`), `Icon` de Lucide y `ParentId`, más las acciones (`create`, `edit`, `delete`) con `CreateAction(...)`.
2. **`PermissionTranslations.cs`** (`src/AuthCheck.Infrastructure/Persistence/Seeders/PermissionTranslations.cs`):
   - Añadir las traducciones `(Es, En)` para cada nuevo `KeyName` en `_translations`.
3. **`PermissionRuntimeSeeder.cs`** (`src/AuthCheck.Infrastructure/Persistence/Seeders/PermissionRuntimeSeeder.cs`):
   - Al arrancar `AuthCheck.Api`, inserta/actualiza los permisos declarados en `SystemAcSeeder`. Si la base de datos ya tiene usuarios/roles creados, recuerda asignar los nuevos permisos al rol desde Administración (o limpiar/re-sembrar los permisos del seeder antes de levantar).


