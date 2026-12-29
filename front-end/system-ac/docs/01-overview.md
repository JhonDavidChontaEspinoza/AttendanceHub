# 01. Visión general del sistema

## 1. Propósito
System AC gestiona el abastecimiento de insumos de comedor de un campamento minero. Cubre dos necesidades conectadas:

1. **Requisición de insumos:** el solicitante pide los productos para producir desayuno, almuerzo y cena de una fecha, respetando el presupuesto por ración de la operación.
2. **Kardex de almacén:** controla el stock físico y valorizado (promedio ponderado) de cada producto por almacén, y registra cada movimiento que lo cambia.

El enlace entre ambas es el **despacho**: una requisición aprobada, al despacharse, genera la salida de stock en el Kardex.

### Problemas que resuelve
- Evitar que una comida se produzca con insumos que superan su presupuesto por ración.
- Saber qué productos y cuántos salen del almacén para cada comida.
- Mantener un saldo y un costo promedio confiables, sin stock negativo.
- Cerrar periodos mensuales con una foto de saldos que no se altera después.

## 2. Usuarios y roles de negocio
| Rol | Qué hace |
|---|---|
| Solicitante | Crea requisiciones para una operación y fecha de producción |
| Aprobador | Aprueba o anula requisiciones |
| Almacenero | Despacha requisiciones y registra entradas, ajustes y transferencias |
| Administrador de datos | Mantiene los maestros (productos, presupuestos, operaciones, etc.) |
| Contabilidad | Consulta el Kardex valorizado y cierra el periodo |

Hoy el sistema solo distingue usuarios autenticados: no aplica permisos por rol (ver sección 5).

## 3. Dentro del dominio
### 3.1 Maestros
Unidades de medida, operaciones/campamentos, tipos de comida (Desayuno, Almuerzo, Cena; solo lectura), tipos de movimiento, presupuesto por ración (por operación y comida, con vigencia), terceros (proveedores y solicitantes), almacenes, categorías y productos.

### 3.2 Requisiciones
- **Ordinaria:** una por operación, fecha de producción y comida. Lleva raciones por comida y cantidades por producto para desayuno, almuerzo y cena. El costo por ración de cada comida no puede superar su presupuesto.
- **Especial:** sin tope de costo ni raciones; exige un motivo y usa solo la cantidad especial.
- **Ciclo de vida:** Borrador → Aprobada → Despachada. Anulada desde Borrador o Aprobada. Una despachada no se anula; se corrige con un ajuste.
- **Color por estado:** en la tabla "Requisiciones registradas" cada fila se pinta según su estado, para identificarlo de un vistazo.

  | Estado | Color de la fila | Acciones habilitadas |
  |---|---|---|
  | Borrador | Gris neutro | Aprobar, Anular |
  | Aprobada | Azul | Despachar, Anular |
  | Despachada | Verde | Ninguna (solo Ver) |
  | Anulada | Rosado ámbar | Ninguna (solo Ver) |

  Aprobar y Despachar piden confirmación en un diálogo antes de ejecutarse.
- **Costo congelado:** el costo unitario de cada línea se fija al crear la requisición, tomado del precio de referencia del producto.
- **Reporte:** PDF con presupuesto por comida, productos que salen para cada comida y resumen consolidado con total.

### 3.3 Kardex
- Entradas (compras), ajustes y transferencias entre almacenes.
- Consumo por despacho de requisición.
- Valorización por promedio ponderado: las entradas recalculan el costo, las salidas lo usan sin modificarlo.
- Consultas: Kardex físico, valorizado y matriz diaria, con exportación a CSV.
- Cierre mensual de periodo con foto de saldos; un periodo cerrado rechaza movimientos.

## 4. Fuera del dominio
Lo siguiente **no** forma parte de System AC:

| Tema | Situación |
|---|---|
| Autenticación y emisión de tokens | Lo hace el servicio externo `AuthCheck.Service`. System AC solo valida el JWT |
| Compras, órdenes de compra y cuentas por pagar | No existe. Una entrada de stock registra la compra ya hecha, sin gestionar el proceso |
| Facturación, contabilidad general y asientos | No existe. Solo se expone el valor del inventario |
| Recetas y estandarización de platos | No existe. El solicitante arma las cantidades por producto manualmente |
| Planificación de menús y pronóstico de demanda | No existe |
| Lotes, vencimientos y trazabilidad por lote | No existe. El stock es por producto y almacén |
| Stock negativo | No se permite nunca |
| Gestión de listas de precios por periodo | Se retiró. El costo viene del precio de referencia del producto |
| Reapertura de un periodo cerrado | No hay operación para reabrir; solo cerrar |
| Multi-empresa | No hay aislamiento por empresa en el modelo de datos |

## 5. Limitaciones conocidas
- No hay roles ni permisos finos; cualquier usuario autenticado puede ejecutar todas las acciones, incluido cerrar un periodo.
- El usuario que registra el despacho se guarda fijo (`UsuarioId = 1`) y el auditado de movimientos usa `"api"`, no el usuario real.
- El cierre de periodo es irreversible desde la API.
- El presupuesto por ración se valida solo al crear o editar una requisición ordinaria, no al aprobar o despachar.

## 6. Arquitectura en una vista
| Capa | Tecnología |
|---|---|
| Frontend | Angular 22, TanStack Table, jsPDF para reportes |
| Backend | .NET 10, Minimal APIs, EF Core 10, PostgreSQL |
| Autenticación | JWT validado contra emisor externo |
| API | REST bajo `/api/v1`, documentada con OpenAPI y Scalar |

```
Solicitante ──► Requisición (Borrador) ──► Aprobada ──► Despacho ──► Movimiento de Kardex
                      │                        │                          │
                      └──► Anulada ◄───────────┘                  Saldo por producto y almacén
                                                                          │
                                                                  Cierre mensual de periodo
```

## 7. Glosario
| Término | Significado |
|---|---|
| Operación / campamento | Unidad que consume los insumos y tiene su presupuesto por ración |
| Ración | Porción de una comida; el presupuesto se define por ración |
| Presupuesto por ración | Monto máximo de insumos por ración, por operación y tipo de comida, con vigencia |
| Requisición ordinaria / especial | Pedido regular por comida / pedido excepcional con motivo y sin tope |
| Despacho | Entrega de una requisición aprobada que descuenta stock |
| Kardex | Registro cronológico de movimientos de un producto en un almacén |
| Promedio ponderado | Método de costeo: el costo se recalcula en cada entrada |
| Periodo | Mes contable; al cerrarse no admite movimientos |

## 8. Índice de la documentación
| Documento | Contenido |
|---|---|
| `01-overview.md` | Este documento |
| `fe-fase1.md`, `fe-fase2.md` | Planes de construcción del frontend |
| `back-end/SystemAcApi/docs/fase1.md` | Diseño del backend y reglas de negocio detalladas |
