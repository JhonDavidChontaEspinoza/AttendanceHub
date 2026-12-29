# Arquitectura del Backend: SystemAcApi

Este documento describe los principios arquitectónicos, la estructura de carpetas, las convenciones de código y los flujos de ejecución adoptados en el backend **SystemAcApi**, construido sobre **.NET 10** y alineado a los lineamientos de la skill **`net10-vertical-slice`**.

---

## 1. Principios Fundamentales

El backend implementa **Vertical Slice Architecture (VSA)** combinada con **MinimalCqrs** y **ASP.NET Core Minimal APIs**.

A diferencia de las arquitecturas tradicionales por capas (donde el código se organiza horizontalmente en *Controllers*, *Services*, *Repositories*), aquí el código se organiza **verticalmente alrededor de casos de uso y dominios de negocio**.

```mermaid
graph TD
    subgraph Arquitectura Tradicional (Capas Horizontales)
        C[Controllers] --> S[Services] --> R[Repositories] --> D[(Base de Datos)]
    end

    subgraph Vertical Slice Architecture (SystemAcApi)
        S1[Slice: Crear Producto] --> EF1[(PostgreSQL / EF Core)]
        S2[Slice: Despachar Requisición] --> EF1
        S3[Slice: Consultar Kardex] --> EF1
    end
```

### Principales Beneficios:
1. **Alta cohesión y bajo acoplamiento**: Todo lo que necesita un caso de uso (contrato HTTP, validación, lógica de aplicación y DTO de respuesta) vive en el mismo directorio.
2. **Facilidad de mantenimiento y refactorización**: Modificar o eliminar un endpoint no genera efectos secundarios en otros casos de uso.
3. **Cero sobrecarga de abstracciones innecesarias**: No existen interfaces 1:1 artificiales (`IProductoService`, `IProductoRepository`) cuando la persistencia directa con EF Core y las reglas de dominio en el slice son más transparentes y mantenibles.
4. **Adopción de características modernas de C# 13 / .NET 10**:
   - *Primary Constructors* en clases y manejadores.
   - *Records* inmutables para Requests (Commands/Queries) y Responses.
   - Minimal APIs de alto rendimiento con validación y documentación OpenAPI nativa.

---

## 2. Estructura General del Proyecto

El código fuente en `SystemAcApi` está organizado en tres raíces principales:

```
back-end/SystemAcApi/SystemAcApi/
├── Common/                      # Aspectos transversales de la aplicación
│   ├── Api/                     # Utilidades de paginación y contratos API comunes
│   ├── Authentication/          # Configuración y validación de JWT externo
│   ├── Endpoints/               # Método de extensión central (MapEndpoints)
│   ├── Errors/                  # Manejo global de excepciones (RFC 9457 ProblemDetails)
│   └── Persistence/             # Reenvíos y alias de compatibilidad
│
├── Infrastructure/              # Implementación técnica y persistencia de datos
│   └── Persistence/
│       ├── AppDbContext.cs      # DbContext de EF Core (auditoría automática, esquemas)
│       ├── AppDbContextFactory.cs # Factoría para herramientas de EF Core CLI
│       ├── ModelBuilderAuditExtensions.cs # Extensiones para auditoría global
│       ├── EntityConfig/        # IEntityTypeConfiguration<T> Fluent API por entidad
│       │   ├── MasterEntityConfigs.cs
│       │   └── InventoryEntityConfigs.cs
│       ├── Migrations/          # Migraciones versionadas de EF Core
│       └── Seeders/             # Inicialización de datos maestros y catálogos iniciales
│
└── Features/                    # Slices verticales por dominio de negocio (en plural)
    ├── Almacenes/
    ├── Categorias/
    ├── Kardex/
    ├── Operaciones/
    ├── PresupuestosRacion/
    ├── Productos/
    ├── Requisiciones/
    ├── Terceros/
    ├── TiposComida/
    ├── TiposMovimiento/
    └── UnidadesMedida/
```

---

## 3. Anatomía de una Feature (Slice Vertical)

Cada directorio bajo `Features/` representa un agregado o dominio funcional en **plural** (ej. `Productos`, `Requisiciones`, `Kardex`).

### Estructura interna de una Feature:

```
Features/{FeatureNamePlural}/
├── Shared/                      # Dominio compartido exclusivo de la feature
│   ├── {FeatureSingular}.cs     # Modelos de dominio internos o alias
│   ├── {FeatureSingular}Rules.cs# Reglas de negocio y validaciones de dominio
│   ├── {FeatureSingular}Status.cs# Estados válidos y catálogos de la feature
│   └── [Servicios de Dominio]   # (Opcional) Lógica matemática compleja (ej. Kardex)
│
├── {Operation1}/                # Caso de uso específico (ej. Create, List, Update, Cancel)
│   ├── Command.cs | Query.cs    # Modelo inmutable de entrada (ICommand o IQuery)
│   ├── Handler.cs               # Lógica de aplicación (MinimalCqrs Handler<TReq, TRes>)
│   ├── Endpoint.cs              # Definición de ruta HTTP Minimal API
│   └── Response.cs              # DTO seguro de salida
│
└── {FeatureNamePlural}Endpoints.cs # Orquestador que expone Map{Feature}Endpoints()
```

### Ejemplo real (`Features/Productos`):
```
Features/Productos/
├── Shared/
│   ├── Producto.cs
│   ├── ProductoRules.cs
│   └── ProductoStatus.cs
├── Create/
│   ├── Command.cs
│   ├── Handler.cs
│   ├── Endpoint.cs
│   └── Response.cs
├── Update/
│   ├── Command.cs
│   ├── Handler.cs
│   ├── Endpoint.cs
│   └── Response.cs
├── Delete/
│   ├── Command.cs
│   ├── Handler.cs
│   ├── Endpoint.cs
│   └── Response.cs
├── List/
│   ├── Query.cs
│   ├── Handler.cs
│   ├── Endpoint.cs
│   └── Response.cs
└── ProductosEndpoints.cs
```

---

## 4. Convenciones de Código y MinimalCqrs

### 4.1. Separación de Comandos y Consultas (CQRS)
- **Operaciones de escritura (Create, Update, Delete, Cancel, Approve, Dispatch)**:
  - Usan `Command.cs`: `public sealed record Command(...) : ICommand<IHandlerResponse<Response>>;`
  - Utilizan `app.MapPostHandler`, `app.MapPutHandler` o `app.MapDeleteHandler`.
- **Operaciones de lectura (List, GetById, Search)**:
  - Usan `Query.cs`: `public sealed record Query(...) : IQuery<IHandlerResponse<Response>>;`
  - Utilizan `app.MapGetHandler`.

### 4.2. Handlers con Primary Constructors
Los manejadores heredan de `MinimalCqrs.Handler<TRequest, TResponse>` e inyectan sus dependencias de forma concisa mediante *Primary Constructors*:

```csharp
namespace SystemAcApi.Features.Productos.Create;

public sealed class Handler(AppDbContext dbContext) : Handler<Command, Response>
{
    public override async Task<IHandlerResponse<Response>> ExecuteAsync(Command command, CancellationToken ct)
    {
        // 1. Validar reglas de negocio
        ProductoRules.Validate(command.Codigo, command.Nombre, command.Precio, command.UnidadMedidaId, command.CategoriaId);

        // 2. Persistir entidad
        var entity = new Producto { ... };
        dbContext.Productos.Add(entity);
        await dbContext.SaveChangesAsync(ct);

        // 3. Retornar respuesta mediante helper Success(...)
        return Success(new Response(entity.Id, entity.Codigo, entity.Nombre, entity.Precio, ...));
    }
}
```

### 4.3. Endpoints HTTP
El archivo `Endpoint.cs` se enfoca únicamente en el contrato de transporte HTTP, delegando el procesamiento al `Handler`:

```csharp
namespace SystemAcApi.Features.Productos.Create;

public static class Endpoint
{
    public static WebApplication MapCreateProductoEndpoint(this WebApplication app)
    {
        app.MapPostHandler<Command, Response>("/api/v1/productos")
            .WithName("CreateProducto")
            .WithTags("Productos");

        return app;
    }
}
```

Para operaciones que combinan parámetros de ruta y cuerpo (ej. `PUT /recurso/{id:long}`) o acciones sobre rutas (ej. `POST /recurso/{id:long}/accion`), el endpoint recibe explícitamente los parámetros de ruta (`long id`) y el cuerpo (`InputModel body`), ensambla el `Command(id, body)` e invoca al `Handler` mediante `IServiceResolver`, retornando `result.ToHttpResult()`. Esto evita que el deserializador JSON asuma que la ruta viene en el cuerpo y previene valores nulos en tiempo de ejecución.

Para endpoints de descarga de archivos o payloads no serializables en JSON (como la exportación CSV en `Kardex/ExportarMatriz`), se inyecta `IServiceResolver` de `MinimalCqrs` para ejecutar el caso de uso y retornar `Results.File(...)`.

---

## 5. Persistencia y Auditoría Automática

1. **Esquema Dedicado**:
   Todas las tablas del sistema se generan dentro del esquema `system_ac` en PostgreSQL.

2. **Entidades y Configuración**:
   - Las configuraciones de entidades están desacopladas en `Infrastructure/Persistence/EntityConfig/` utilizando clases `IEntityTypeConfiguration<T>`.
   - Se registran automáticamente en el `AppDbContext` mediante:
     ```csharp
     modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
     ```

3. **Auditoría Transversal**:
   - Todas las entidades que heredan de `AuditEntity` (`CreadoPor`, `CreadoEn`, `ModificadoPor`, `ModificadoEn`) son interceptadas en `AppDbContext.SaveChangesAsync()` para asignar marcas de tiempo UTC y usuarios de forma transparente.

---

## 6. Autenticación y Seguridad

- **Validación de JWT Externo**:
  El API no emite credenciales ni gestiona passwords. Se conecta a un Identity Provider / servicio de autenticación centralizado (`AuthCheck.Service`) mediante `Common/Authentication/ExternalJwtOptions.cs`.
- **Política por Defecto**:
  Todos los endpoints requieren autenticación de forma predeterminada mediante la directiva `RequireAuthenticatedUser()`, a menos que se marque explícitamente `.AllowAnonymous()`.
- **CORS**:
  Restringido a los orígenes del frontend autorizados configurados en `appsettings.json` o variables de entorno.

---

## 7. Documentación Interactiva (Scalar OpenAPI)

El backend expone su catálogo de endpoints sin dependencias de Swagger tradicional:
- **OpenAPI 3.1**: Generado por `Microsoft.AspNetCore.OpenApi` en `/openapi/v1.json`.
- **Scalar UI**: Visualizador interactivo de APIs integrado con `Scalar.AspNetCore`, accesible en desarrollo en:
  ```
  https://localhost:7107/scalar
  ```

---

## 8. Estrategia de Pruebas

La solución incluye dos proyectos de pruebas en `tests/`:

1. **`SystemAc.UnitTests`**:
   - Pruebas unitarias puras y de ejecución ultrarrápida (en memoria).
   - Cobertura de cálculos de costo promedio ponderado en `ValorizacionServiceTests`.
   - Verificación estricta de arranque y mapeo de metadatos de rutas en `EndpointMappingValidationTests` (asegura que ninguna Minimal API falle por inferencia errónea de parámetros en tiempo de ejecución).
   - Pruebas de configuración JWT (`ExternalJwtOptionsTests`).

2. **`SystemAc.IntegrationTests`**:
   - Pruebas de integración sobre contenedores reales de PostgreSQL usando `Testcontainers.PostgreSql`.
   - Verificación de ejecución de migraciones y constraints de base de datos.

---

## 9. Flujo para Crear un Nuevo Slice

Para agregar un nuevo caso de uso (por ejemplo, `Desactivar` en `Almacenes`):

1. **Crear carpeta de la operación**: `Features/Almacenes/Desactivar/`.
2. **Definir Request**: Crear `Command.cs` con los datos necesarios (ej. `long Id`).
3. **Definir Response**: Crear `Response.cs` con el resultado esperado.
4. **Implementar Handler**: Crear `Handler.cs` heredando de `Handler<Command, Response>`, inyectando `AppDbContext`.
5. **Definir Endpoint**: Crear `Endpoint.cs` mapeando la ruta con `app.MapPutHandler<Command, Response>("/api/v1/almacenes/{id:long}/desactivar")`.
6. **Registrar en Feature**: Invocar el nuevo endpoint en `AlmacenesEndpoints.cs`.
7. **Verificar**: Ejecutar `dotnet test` para asegurar compilación limpia y pruebas unitarias exitosas.
