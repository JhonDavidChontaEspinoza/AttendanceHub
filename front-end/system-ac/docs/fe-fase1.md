# Frontend fase 1: Maestros

## 1. Objetivo
Agregar los maestros que necesita el sistema de requisición y Kardex, reutilizando el CRUD genérico que ya existe, y dejar la pantalla de requisición leyendo el presupuesto por ración desde los maestros en lugar del valor fijo de 5.00.

Los datos siguen en memoria (sin backend). Se diseñan para cambiar luego a llamadas HTTP sin tocar las pantallas.

## 2. Alcance
Nuevos maestros bajo el grupo **Maestros** del sidebar:

| Maestro | Ruta | Acciones |
|---|---|---|
| Unidades de medida | `/maestros/unidades-medida` | nuevo, editar, eliminar |
| Operaciones / campamentos | `/maestros/operaciones` | nuevo, editar, eliminar |
| Tipos de comida | `/maestros/tipos-comida` | solo lectura |
| Tipos de movimiento | `/maestros/tipos-movimiento` | nuevo, editar |
| Presupuesto por ración | `/maestros/presupuestos-racion` | nuevo, editar |
| Terceros | `/maestros/terceros` | nuevo, editar, eliminar |

Cambios a lo existente:
- Productos: agregar categoría y unidad de medida como campos de lista.
- Almacenes: quitar el campo "Permite stock negativo".
- Requisición: leer el presupuesto por ración de los maestros.

## 3. Archivos a modificar

| Archivo | Cambio |
|---|---|
| `public/data/sidebar.json` | Grupo "Maestros" con las rutas anteriores y sus acciones |
| `src/app/features/crud/crud.config.ts` | Tipos `select` y `date`, nuevas configuraciones y las listas `options` |
| `src/app/features/crud/crud-page.ts` y `.html` | Renderizar `select` y `date`, y mostrar la etiqueta de la opción en la tabla |
| `src/app/app.routes.ts` | Rutas de los nuevos maestros |
| `src/app/features/maestros/master-data.service.ts` (nuevo) | Fuente de datos compartida con signals |
| `src/app/features/inventory/requisition-page.ts` | Presupuesto desde el servicio |

## 4. Paso a paso

### 4.1 Extender `CrudField`
En `crud.config.ts`:
```ts
export interface CrudField {
  key: string;
  label: string;
  type: 'text' | 'number' | 'boolean' | 'select' | 'date';
  required?: boolean;
  options?: () => { value: string | number; label: string }[]; // solo para select
}
```
Las opciones son una función para que lean los datos actuales del servicio (por ejemplo, los registros recién creados).

### 4.2 Servicio de datos compartido
Crear `master-data.service.ts` (`providedIn: 'root'`) con un signal por maestro: `unidadesMedida`, `operaciones`, `tiposComida`, `tiposMovimiento`, `presupuestos`, `terceros`, `productos`.
- Carga inicial con los datos semilla de la sección 5.
- Métodos `list`, `create`, `update`, `remove` por maestro. Esta es la única capa que se reemplaza por `HttpClient` cuando exista el backend.
- Método `presupuestoVigente(operacionId, tipoComidaCodigo, fecha): number | null` que devuelve el monto cuya vigencia contiene la fecha.

El `CrudPage` actual guarda sus filas en un signal local. Cámbialo para leer y escribir en el servicio, de modo que lo que se crea en un maestro aparezca en los selects de los otros.

### 4.3 Configuraciones nuevas
Crear una constante por maestro, siguiendo el patrón de `ALMACENES`:

```ts
export const UNIDADES_MEDIDA: CrudConfig = {
  route: '/maestros/unidades-medida',
  title: 'Mantenimiento de unidades de medida',
  subtitle: 'Define las unidades en que se miden los insumos.',
  entity: 'unidad de medida',
  listTitle: 'Unidades de medida',
  columns: [
    { key: 'id', label: 'ID' },
    { key: 'codigo', label: 'Código' },
    { key: 'nombre', label: 'Nombre' },
  ],
  fields: [
    { key: 'codigo', label: 'Código', type: 'text', required: true },
    { key: 'nombre', label: 'Nombre', type: 'text', required: true },
  ],
  rows: [],
};
```

Campos por maestro:

| Maestro | Campos |
|---|---|
| Unidades de medida | codigo, nombre |
| Operaciones | codigo, nombre, activo |
| Tipos de comida | codigo, nombre (solo lectura) |
| Tipos de movimiento | codigo, nombre, naturaleza (select: Entrada, Salida, Neutro) |
| Presupuesto por ración | operacion (select), tipoComida (select), monto (number), vigenteDesde (date), vigenteHasta (date, opcional) |
| Terceros | documento, nombre, esProveedor, esSolicitante |

Productos: agregar `categoria` y `unidadMedida` (select) a `fields`, y a `columns` para mostrarlos.

### 4.4 Validaciones del formulario
Agregar en `CrudPage.save()` validaciones por maestro, definidas en la configuración con un campo opcional `validate?: (value, rows, editingId) => string | null`:
- **Código único** en unidades de medida, operaciones, tipos de movimiento y productos.
- **Presupuesto:** monto mayor a 0, `vigenteHasta` no menor a `vigenteDesde`, y sin solapamiento con otro presupuesto de la misma operación y comida.
- **Documento del tercero:** único.

Mostrar el mensaje de error bajo el campo o sobre los botones del modal, con `role="alert"`.

### 4.5 Tipo `select` y `date` en la plantilla
En `crud-page.html`, dentro del `@for` de campos, agregar el caso `select`:
```html
@else if (field.type === 'select') {
  <div>
    <label class="label" [for]="'f-' + field.key">{{ field.label }}</label>
    <select class="input" [id]="'f-' + field.key" [formControlName]="field.key">
      <option value="">Seleccione…</option>
      @for (opt of field.options?.(); track opt.value) {
        <option [value]="opt.value">{{ opt.label }}</option>
      }
    </select>
  </div>
}
```
El tipo `date` ya funciona con el `<input [type]="field.type">` existente. En la tabla, mostrar la etiqueta de la opción en lugar del valor guardado para los `select`, y las fechas con formato `dd/MM/yyyy`.

### 4.6 Rutas
En `app.routes.ts`, importar las constantes y registrar:
```ts
{ path: 'maestros/unidades-medida', loadComponent: crudPage, data: { crud: UNIDADES_MEDIDA } },
// …una por maestro
```

### 4.7 Sidebar
En `public/data/sidebar.json`, agregar el grupo:
```json
{
  "label": "Maestros",
  "children": [
    { "label": "Unidades de medida", "route": "/maestros/unidades-medida", "actions": ["nuevo", "editar", "eliminar"] },
    { "label": "Operaciones", "route": "/maestros/operaciones", "actions": ["nuevo", "editar", "eliminar"] },
    { "label": "Tipos de comida", "route": "/maestros/tipos-comida", "actions": [] },
    { "label": "Tipos de movimiento", "route": "/maestros/tipos-movimiento", "actions": ["nuevo", "editar"] },
    { "label": "Presupuesto por ración", "route": "/maestros/presupuestos-racion", "actions": ["nuevo", "editar"] },
    { "label": "Terceros", "route": "/maestros/terceros", "actions": ["nuevo", "editar", "eliminar"] }
  ]
}
```
Las acciones que define el sidebar son las que `CrudPage` muestra, así que "Tipos de comida" queda de solo lectura sin código extra.

### 4.8 Integrar el presupuesto en la requisición
En `requisition-page.ts`:
- Reemplazar la constante `BUDGET_PER_SERVING` por `inject(MasterDataService).presupuestoVigente(operacionId, comida, fechaProduccion)`.
- Cambiar el campo de texto "Operación / campamento" por un `select` con las operaciones activas.
- Si no hay presupuesto vigente para esa operación, comida y fecha, mostrar el aviso "Sin presupuesto vigente" y bloquear el registro de esa comida.
- Mostrar la validación solo con el presupuesto vigente, no con 5.00 fijo.

### 4.9 Almacenes
Quitar el campo `stockNegativo` de `ALMACENES` (columnas, campos y filas), porque ninguna salida puede dejar stock negativo.

## 5. Datos semilla
| Maestro | Datos |
|---|---|
| Unidades de medida | Kg, Lt, Un |
| Operaciones | VICUS (activa) |
| Tipos de comida | DESAYUNO, ALMUERZO, CENA |
| Tipos de movimiento | Compra (Entrada), Consumo por requisición (Salida), Ajuste de entrada, Ajuste de salida, Transferencia de salida, Transferencia de entrada |
| Presupuesto por ración | VICUS: desayuno 5.00, almuerzo 5.00, cena 5.00, vigente desde 01/01/2023 sin fecha de fin |
| Terceros | Uno de ejemplo como proveedor y uno como solicitante |

## 6. Criterios de aceptación
- [ ] El sidebar muestra el grupo "Maestros" con las 6 opciones.
- [ ] Cada maestro permite listar, crear, editar y eliminar según las acciones del sidebar.
- [ ] "Tipos de comida" no muestra botones de alta, edición ni baja.
- [ ] Los selects de producto (categoría, unidad de medida) y de presupuesto (operación, comida) muestran los datos de los otros maestros.
- [ ] No se pueden repetir códigos.
- [ ] No se pueden crear dos presupuestos que se solapen para la misma operación y comida.
- [ ] La requisición toma el presupuesto del maestro y bloquea con el monto vigente.
- [ ] Almacenes ya no tiene "Permite stock negativo".
- [ ] `npm run build` y `npm test` pasan.

## 7. Pruebas
- Prueba unitaria de `MasterDataService.presupuestoVigente`: dentro, fuera y en el borde del rango.
- Prueba unitaria de la validación de solapamiento de presupuestos.
- Prueba de `CrudPage` con una configuración que incluya un `select`.
- Prueba manual en el navegador: crear un presupuesto de 4.00 para VICUS desayuno, entrar a Requisición con un costo de 4.33 por ración y comprobar que se rechaza.

## 8. Fuera de alcance de esta fase
Lista de precios, selección de productos del catálogo en la requisición, requisición especial, movimientos y Kardex. Siguen en las fases 2 a 8 del plan.