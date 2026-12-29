# Reglas de Diseño: .NET 10 Clean Architecture

## 1. Estructura de Capas Obligatoria

El proyecto debe dividirse estrictamente en 4 capas desacopladas:

- **Domain**: Entidades, objetos de valor (Value Objects), excepciones del dominio e interfaces de repositorios. Cero dependencias externas.
- **Application**: Casos de uso (UseCases), mapeos, DTOs y validaciones. Depende únicamente de *Domain*.
- **Infrastructure**: Implementación de repositorios (Entity Framework Core), servicios externos (Email, NubeFact, etc.) y persistencia. Depende de *Application*.
- **Presentation / Api**: Controladores (Minimal APIs o controladores clásicos de .NET 10), autenticación (JWT/Identity) y manejo de Middlewares. Depende de *Infrastructure* y *Application*.

## 2. Estándares de .NET 10 y C# 14

- Usar siempre **File-Scoped Namespaces** para reducir la indentación.
- Utilizar **Primary Constructors** en servicios, controladores y casos de uso para la inyección de dependencias.
- Implementar tipos **`record`** para DTOs, Requests y Responses (inmutabilidad por defecto).
- Aprovechar las mejoras de rendimiento de .NET 10 en LINQ y colecciones.

## 3. Patrón de Casos de Uso (UseCases) y Controladores Directos

- No se utiliza el patrón CQRS ni bibliotecas de mediación como MediatR.
- En su lugar, toda la lógica de negocio se expone a través de Casos de Uso estructurados en la capa de **Application**. Cada caso de uso debe seguir el siguiente patrón de diseño:
  - **Request**: Un record que representa los datos de entrada (ej. `LoginRequest`).
  - **Response**: Un record que representa los datos de salida (ej. `LoginResponse`).
  - **Validator**: Validación de reglas de entrada con FluentValidation (ej. `LoginValidator`).
  - **UseCase**: Clase encargada de ejecutar la lógica del negocio inyectando los servicios necesarios mediante Primary Constructors (ej. `LoginUseCase`).
- No se permite lógica de negocio dentro de los controladores; estos deben inyectar directamente el UseCase correspondiente mediante inyección de dependencias y delegar la ejecución a este de forma directa.
- El manejo de errores debe ser centralizado mediante un Middleware de excepciones global en la capa de Presentación.

## 4. Configuración de Entidades y Sembrado de Datos (Seeders) en Infrastructure

- **AppDbContext Limpio**: La clase `AppDbContext` no debe contener configuraciones detalladas de Fluent API de las entidades ni datos semilla (seeders) declarados directamente dentro de su definición o en su método `OnModelCreating`.
- **Configuraciones de Entidades Separadas (EntityConfig)**: Cada entidad debe tener su propia clase de configuración independiente que implemente `IEntityTypeConfiguration<T>`, ubicada dentro de la carpeta `Persistence/EntityConfig/` (ej. `Persistence/EntityConfig/PermissionConfig.cs`). Estas configuraciones se aplican de forma automática usando `builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());` en `OnModelCreating`.
- **Datos Semilla Desacoplados (Seeders)**: Todo el sembrado de datos (seeding) de la base de datos debe estar estructurado en clases especializadas ubicadas en la carpeta `Persistence/Seeders/` (ej. `Persistence/Seeders/InventoryZenithPermissionSeeder.cs`), manteniéndose totalmente fuera del archivo `AppDbContext.cs`.
- **Sembrado Centralizado (ModelSeeders)**: Para evitar acumular decenas de llamadas a seeders individuales dentro de `AppDbContext.cs` a medida que crece el proyecto, todas las invocaciones a seeders deben agruparse en una sola clase centralizadora `Persistence/Seeders/ModelSeeders.cs` con el método `SeedAll(ModelBuilder builder)`. De esta forma, en el método `OnModelCreating` de `AppDbContext.cs` solo se realizará una única llamada limpia: `ModelSeeders.SeedAll(builder);`.

## 5. Regla de Refactorización para OnModelCreating

- **Objetivo**: Mantener `OnModelCreating` como un orquestador de alto nivel, evitando lógica de infraestructura, reflexión, eliminación de metadatos o sembrado de datos directamente dentro del método.
- **Límites de Contenido en OnModelCreating**:
  - **Solo puede contener**:
    1. `base.OnModelCreating(builder)`
    2. Configuración global del modelo (schema, convenciones globales, filtros globales).
    3. Registro de configuraciones mediante `ApplyConfigurationsFromAssembly`.
    4. Registro de configuraciones especiales que requieran dependencias runtime.
  - **No debe contener**:
    1. Búsqueda o manipulación directa de metadatos (`Metadata`, `GetIndexes`, `RemoveIndex`, etc.).
    2. Lógica de reflexión personalizada.
    3. Lógica de seeders.
    4. Configuración detallada de entidades.
- **Clases Especializadas de Apoyo**: Toda manipulación de índices o metadatos debe moverse a clases o extensiones especializadas según corresponda:
  - `IdentityModelCustomization` (ej. para remover/ajustar índices predeterminados de Identity).
  - `ModelBuilderExtensions` (ej. extensiones generales para manipulación de esquemas).
  - `ModelConventions` (ej. para configurar convenciones globales de base de datos).
- **Llamada de Sembrado única**: El sembrado de datos debe agruparse en una única llamada: `ModelSeeders.SeedAll(builder);`.
- **Límite de Tamaño**: Si `OnModelCreating` supera aproximadamente las 40 líneas de código o contiene más de una responsabilidad, el agente debe proponer una extracción a extensiones o clases especializadas.

## 6. Gestión de Tipos Referenciales Anulables (NRT)

- **Objetivo**: Asegurar que la aplicación sea tolerante a nulos en tiempo de ejecución, eliminando todas las advertencias del compilador (`CS8600` a `CS8655`) mediante una gestión explícita y segura.
- **Cláusulas de Guarda Prontas (Early Guards)**: Cualquier objeto obtenido de servicios externos o base de datos que sea opcional (`?`) debe validarse de inmediato mediante una cláusula de guarda (ej. `ArgumentNullException.ThrowIfNull(obj)` o `if (obj is null) return Result.Failure(...)`) antes de desreferenciar sus miembros.
- **Valores de Respaldo Coalescentes**: Si una propiedad del framework es anulable (ej. propiedades heredadas de ASP.NET Core Identity como `User.Email` o `Role.Name`), se debe proveer un valor de respaldo lógico con el operador `??` (ej. `user.Email ?? string.Empty`) o arrojar una excepción si el dato es estrictamente requerido para el caso de uso.
- **Alineación de Firmas**: No se permite pasar colecciones con tipos anulables (ej. `List<string?>`) a firmas de métodos que esperan tipos no anulables (ej. `IEnumerable<string>`). Se debe filtrar explícitamente la nulabilidad o asegurar la inmutabilidad de la colección origen.
- **Evitar el Operador de Indulgencia de Nulos (`!`)**: El uso de `!` (null-forgiving operator) debe limitarse únicamente a escenarios donde el framework garantice la inyección del valor en tiempo de ejecución (como propiedades de navegación requeridas de EF Core). Para el resto, se deben usar comprobaciones reales.




