# Backend system-ac: .NET 10, Vertical Slice

## 1. Objetivo
API REST para requisición de insumos (desayuno, almuerzo, cena y especial) y Kardex físico y valorizado con promedio ponderado.
Este documento cubre la estructura, las reglas de negocio y el orden de construcción.

## 2. Decisiones
| Tema | Decisión |
|---|---|
| Framework | .NET 10, ASP.NET Core Minimal APIs |
| Arquitectura | Vertical Slice: una carpeta por caso de uso, con endpoint, request, validator, handler y response juntos |
| Mediador | Sin MediatR. Cada slice expone `Handle` y se registra por DI. Opcional: Wolverine o Mediator si luego se quiere un pipeline |
| Validación | FluentValidation, por slice |
| Persistencia | EF Core 10 Code First + PostgreSQL, un `AppDbContext` |
| Errores | `ProblemDetails` (RFC 9457) con un middleware global |
| Auth | JWT validado contra emisor externo (`AuthCheck.Service`). Este API no expone login propio |
| Tests | xUnit + Testcontainers (PostgreSQL) para integración; unit tests para el dominio de valorización |

## 3. Estructura de la solución
```
back-end/
  SystemAc.sln
  src/
    SystemAc.Api/
      Program.cs
      Common/
        Behaviors/          # transacciones, logging
        Errors/             # excepciones de dominio y ProblemDetails
        Persistence/
          AppDbContext.cs
          Configurations/   # IEntityTypeConfiguration por entidad
          Migrations/
        Endpoints/          # extensión que mapea todos los slices
      Domain/               # entidades y reglas puras compartidas
        Inventario/
        Requisiciones/
        Kardex/
      Features/
        Maestros/
          UnidadesMedida/   # CrearUnidadMedida, EditarUnidadMedida, ListarUnidadesMedida ...
          Operaciones/
          TiposComida/
          TiposMovimiento/
          PresupuestosRacion/
          Terceros/
        Inventario/
          Almacenes/
          Categorias/
          Productos/
        Precios/
          ImportarListaPrecio/
          ListarListasPrecio/
          ObtenerPrecios/
        Requisiciones/
          CrearRequisicion/
          EditarRequisicion/
          AprobarRequisicion/
          DespacharRequisicion/
          AnularRequisicion/
          ListarRequisiciones/
          ObtenerRequisicion/
        Kardex/
          RegistrarEntrada/
          RegistrarAjuste/
          RegistrarTransferencia/
          ConsultarKardexFisico/
          ConsultarKardexValorizado/
          ConsultarMatrizDiaria/
          CerrarPeriodo/
        Auth/
          Login/
  tests/
    SystemAc.UnitTests/
    SystemAc.IntegrationTests/
```
Cada slice es una carpeta con un único archivo (o pocos). Ejemplo:
```
Features/Requisiciones/CrearRequisicion/
  CrearRequisicion.cs   # Endpoint + Request + Validator + Handler + Response
```
Regla: un slice no referencia a otro slice. Lo compartido va en `Domain/` o `Common/`.

## 4. Modelo de datos
Todas las tablas llevan `Id` (bigint), `CreadoEn`, `CreadoPor`, `ModificadoEn`, `ModificadoPor` y `Activo` cuando aplica.

### Existentes en el front
- `almacen` (nombre, codigo_sunat, activo). El campo `stock_negativo` se elimina: nunca se permite stock negativo.
- `categoria` (nombre, descripcion, activo)
- `producto` (codigo, nombre, precio, activo). Agregar `unidad_medida_id` y `categoria_id`. `precio` pasa a ser referencia, no costo.

### Maestros
- `unidad_medida` (codigo, nombre)
- `operacion_campamento` (codigo, nombre, activo). Ej. VICUS.
- `tipo_comida` (codigo, nombre). Fijos: DESAYUNO, ALMUERZO, CENA. Se siembran por migración.
- `tipo_movimiento` (codigo, nombre, naturaleza: ENTRADA, SALIDA, NEUTRO). Siembra: COMPRA, CONSUMO_REQUISICION, AJUSTE_ENTRADA, AJUSTE_SALIDA, TRANSFERENCIA_SALIDA, TRANSFERENCIA_ENTRADA.
- `presupuesto_racion` (operacion_id, tipo_comida_id, monto, vigente_desde, vigente_hasta nullable). Los rangos de la misma operación y comida no pueden solaparse.
- `tercero` (documento, nombre, es_proveedor, es_solicitante)

### Precios (hoja `Reporte` del RQ)
- `lista_precio` (periodo `2301`, descripcion, calendario_costo, fecha, estado)
- `lista_precio_detalle` (lista_precio_id, producto_id, valor). Único por lista y producto.

### Requisición
- `requisicion` (id, tipo ORDINARIA|ESPECIAL, operacion_id, solicitante_id, fecha_solicitud, fecha_produccion, estado BORRADOR|APROBADA|DESPACHADA|ANULADA, lista_precio_id, almacen_id, motivo_especial nullable)
- `requisicion_comida` (requisicion_id, tipo_comida_id, raciones, presupuesto_racion). Solo ordinarias.
  Índice único filtrado `(operacion_id, fecha_produccion, tipo_comida_id)` donde la requisición no esté ANULADA. Como el índice cruza tablas, se copian `operacion_id`, `fecha_produccion` y `anulada` en esta tabla, o se valida en el handler dentro de la transacción además de un índice de respaldo.
- `requisicion_detalle` (requisicion_id, producto_id, precio_lista, cantidad_desayuno, cantidad_almuerzo, cantidad_cena, cantidad_especial). Las ordinarias usan las tres primeras y las especiales solo la cuarta.
- `despacho` (requisicion_id único, fecha, usuario_id, movimiento_id)

### Kardex
- `movimiento_cabecera` (id, fecha, tipo_movimiento_id, almacen_origen_id, almacen_destino_id, documento, tercero_id, requisicion_id nullable, estado)
- `movimiento_detalle` (movimiento_id, producto_id, cantidad, costo_unitario, costo_total, saldo_resultante, costo_promedio_resultante)
- `saldo_producto_almacen` (producto_id, almacen_id, stock, costo_promedio, version `xmin` como token de concurrencia). Única por producto y almacén.
- `cierre_periodo` (anio, mes, estado, cerrado_en, cerrado_por)
- `cierre_periodo_saldo` (cierre_id, producto_id, almacen_id, stock_inicial, valor_inicial, stock_final, valor_final)

## 5. Reglas de negocio (obligatorias)

### Valorización (promedio ponderado)
- Entrada: `nuevo_costo = (stock_actual * costo_actual + cantidad * costo_entrada) / (stock_actual + cantidad)`.
- Salida: se valoriza al `costo_promedio` vigente y no lo modifica.
- Transferencia: la salida del origen sale al costo promedio del origen, y esa misma cifra es el costo de entrada del destino.
- Precisión: guardar costos con `decimal(18,6)` y totales con `decimal(18,4)`. Redondear solo al mostrar.

### Stock
- Una salida mayor al saldo del almacén se rechaza con 409 y el detalle de producto, saldo y solicitado.
- Validar y descontar en la misma transacción con `saldo_producto_almacen.version` (`xmin`, concurrencia optimista) y reintento. Alternativa: `SELECT ... FOR UPDATE` sobre la fila de saldo.

### Requisición ordinaria
- Una por operación, fecha de producción y comida. Violarla devuelve 409.
- Las raciones deben ser enteros mayores o iguales a 0, con al menos una comida activa.
- Validación de presupuesto: `costo_operativo_comida = SUM(precio_lista × cantidad) / raciones` y debe ser `<= presupuesto_racion`. Si lo supera, 422 y no se crea.
- Respuesta con ambos costos por comida: a precio de lista y a promedio ponderado (informativo, no bloquea).
- Cantidades en una comida sin raciones se rechazan.

### Requisición especial
- Sin tope de costo ni límite por día, con `motivo_especial` obligatorio.
- No tiene `requisicion_comida`.

### Estados y despacho
- BORRADOR → APROBADA → DESPACHADA. ANULADA desde BORRADOR o APROBADA.
- Solo las BORRADOR se editan.
- Despachar: una sola vez, con las cantidades pedidas sin cambios. En una transacción se genera un `movimiento` de tipo CONSUMO_REQUISICION con todas las líneas y se actualizan los saldos. Si cualquier línea no tiene stock, falla todo.
- Una requisición despachada no se anula. Se corrige con un movimiento de ajuste.

### Fechas y cierres
- No se aceptan movimientos con fecha en un periodo cerrado.
- Un movimiento con fecha anterior dentro del periodo abierto recalcula `saldo_resultante` y `costo_promedio_resultante` de los posteriores, en la misma transacción.

## 6. Endpoints (prefijo `/api/v1`)
| Slice | Método y ruta |
|---|---|
| Maestros | `GET/POST /unidades-medida`, `PUT/DELETE /unidades-medida/{id}` (igual para operaciones, tipos-movimiento, terceros, almacenes, categorias, productos) |
| Tipos de comida | `GET /tipos-comida` (solo lectura) |
| Presupuestos | `GET/POST /presupuestos-racion`, `PUT /presupuestos-racion/{id}` |
| Precios | `POST /listas-precio/importar` (xlsx hoja Reporte), `GET /listas-precio`, `GET /listas-precio/{id}/precios` |
| Requisiciones | `POST /requisiciones`, `GET /requisiciones`, `GET /requisiciones/{id}`, `PUT /requisiciones/{id}`, `POST /requisiciones/{id}/aprobar`, `/despachar`, `/anular` |
| Kardex | `POST /movimientos/entradas`, `/ajustes`, `/transferencias` |
| Consultas | `GET /kardex/fisico`, `/kardex/valorizado`, `/kardex/matriz` (filtros: almacén, producto, desde, hasta) |
| Cierres | `POST /periodos/{anio}/{mes}/cerrar` |
| Auth | Validación de tokens externos en middleware JWT Bearer (sin endpoint local de login) |

Los listados paginan con `page`, `pageSize` y filtros por query string.

## 7. Convenciones de un slice
```csharp
public static class CrearUnidadMedida
{
    public record Request(string Codigo, string Nombre);
    public record Response(long Id, string Codigo, string Nombre);

    public class Validator : AbstractValidator<Request> { /* reglas */ }

    public static void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/unidades-medida", Handle).RequireAuthorization();

    static async Task<IResult> Handle(Request req, IValidator<Request> v, AppDbContext db, CancellationToken ct)
    {
        // validar, persistir, devolver Results.Created(...)
    }
}
```
- Un método `Map` por slice, registrado automáticamente por reflexión en `Program.cs`.
- Fechas en UTC, montos con 2 decimales de visualización y precisión completa internamente.
- Nombres de tablas y columnas en `snake_case`.

## 8. Fases de construcción
1. **Base:** solución, `AppDbContext`, PostgreSQL en Docker, migración inicial Code First, `ProblemDetails` y JWT Bearer contra emisor externo. Docker Compose con PostgreSQL y el API.
2. **Maestros:** unidad de medida, operación, tipo de comida (siembra), tipo de movimiento (siembra), presupuesto de ración, tercero. Mover almacén, categoría y producto aquí. *Esta fase destraba la fase 1 del front.*
3. **Precios:** importar la hoja `Reporte` con ClosedXML y exponer precios por lista.
4. **Entradas y saldos:** `saldo_producto_almacen`, servicio de valorización y los slices de entrada, ajuste y transferencia, con pruebas unitarias de promedio ponderado.
5. **Requisición ordinaria y especial:** crear, editar, aprobar, anular, con unicidad y presupuesto.
6. **Despacho:** genera la salida del Kardex.
7. **Consultas del Kardex:** físico, valorizado y matriz diaria (la foto del Excel), más exportación a Excel.
8. **Cierre mensual.**

## 9. Definición de terminado por slice
- Validator con pruebas.
- Prueba de integración del camino feliz y de cada regla de rechazo.
- Documentado en OpenAPI (Scalar o Swagger).
- Migración aplicada y revisada.

## 10. Casos de prueba de referencia (del Excel `RQ vicus.xlsx`)
- Ajo napuri a 12.99 con cantidades 10, 50 y 60 y 180 raciones por comida: costos 129.90, 649.50 y 779.40, y costo por ración 0.72, 3.61 y 4.33, todos bajo el presupuesto de 5.00.
- Con precio 13 y 70 de cantidad en desayuno: 5.06 por ración, que supera 5.00 y debe rechazarse.
- Kardex: entrada de 20 a 9.00, salida de 18, saldo 2 a 9.00 y valor 18.00 (del Kardex). Luego una entrada de 10 a 12.00 deja promedio `(2×9 + 10×12)/12 = 11.50`.

## 11. Puesta en marcha de la base (fase 1)

1. Copiar `.env.example` a `.env` y reemplazar todos los valores de ejemplo por valores locales. No subir `.env` al repositorio.
2. Desde la raíz del repositorio, ejecutar `docker compose up --build -d`. Compose inicia PostgreSQL y la API cuando la base está saludable.
3. La migración inicial se genera con EF Core Code First y no crea tablas de negocio; estas se incorporan junto con sus entidades en las siguientes fases. Para aplicarla:

```powershell
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=systemac;Username=systemac;Password=<POSTGRES_PASSWORD>"
dotnet ef database update --project SystemAcApi\SystemAcApi.csproj --startup-project SystemAcApi\SystemAcApi.csproj
```

Si `dotnet-ef` no está instalado, instalar una versión compatible con EF Core 10. Al agregar entidades en fases posteriores, generar cada migración con `dotnet ef migrations add <Nombre> --project SystemAcApi\SystemAcApi.csproj --startup-project SystemAcApi\SystemAcApi.csproj --output-dir Common\Persistence\Migrations`.

La API valida los access tokens HS256 de AuthCheck usando el issuer y audience configurados en `Auth:Jwt:Issuer` y `Auth:Jwt:Audience`. La clave compartida se lee de `Auth:Jwt:SigningKey` y nunca debe guardarse en `appsettings.json` ni subirse al repositorio. Para ejecución local desde Visual Studio, guardar la misma clave que usa AuthCheck en User Secrets:

```powershell
dotnet user-secrets set "Auth:Jwt:SigningKey" "<clave-compartida-de-AuthCheck>" --project SystemAcApi\SystemAcApi.csproj
```

Reemplazar el marcador por la clave local; no usarlo como valor literal. Para Docker Compose, configurar `AUTH_JWT_SIGNING_KEY` en `.env` con esa misma clave. El `.env.example` no incluye ninguna clave real.

El origen del frontend debe estar en `Cors:AllowedOrigins`. En desarrollo se permite `http://localhost:4200`; para Compose se configura mediante `CORS_ALLOWED_ORIGIN` en `.env`. El middleware CORS se ejecuta antes de la autenticación para que las solicitudes `OPTIONS` previas del navegador no sean rechazadas por la política global de autorización. En otros entornos, configura únicamente el origen real del frontend.