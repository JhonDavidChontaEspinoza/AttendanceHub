import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import {
  ColumnDef,
  PaginationState,
  Updater,
  injectTable,
  rowPaginationFeature,
  tableFeatures,
} from '@tanstack/angular-table';
import { formatDate } from '../../../../core/date-format';
import type { Row } from '../../../maestros/master-data.service';
import type { KardexKind } from '../../models/movimiento-kardex.model';

export type KardexTableRow = Record<string, unknown>;

const features = tableFeatures({ rowPaginationFeature });

interface ColumnConfig {
  header: string;
  sticky?: boolean;
  stickyLeft?: number;
  width?: number;
  minWidth?: number;
  isLastSticky?: boolean;
  align?: 'left' | 'center' | 'right';
  bold?: boolean;
}

const FISICO_CONFIGS: Record<string, ColumnConfig> = {
  nro: { header: 'N°', sticky: true, stickyLeft: 0, width: 50, minWidth: 50, align: 'center' },
  fecha: { header: 'Fecha', sticky: true, stickyLeft: 50, width: 95, minWidth: 95, align: 'left' },
  codigo: { header: 'Código', sticky: true, stickyLeft: 145, width: 120, minWidth: 120, align: 'left' },
  producto: { header: 'Producto', sticky: true, stickyLeft: 265, width: 180, minWidth: 180, align: 'left' },
  entrada: { header: 'Entrada', sticky: true, stickyLeft: 445, width: 85, minWidth: 85, align: 'right' },
  salida: { header: 'Salida', sticky: true, stickyLeft: 530, width: 85, minWidth: 85, align: 'right' },
  saldo: { header: 'Saldo', sticky: true, stickyLeft: 615, width: 90, minWidth: 90, isLastSticky: true, align: 'right', bold: true },
  descripcion: { header: 'Descripción', minWidth: 200, align: 'left' },
  nombreYApellido: { header: 'Nombre y apellido', minWidth: 180, align: 'left' },
  cargo: { header: 'Cargo', minWidth: 140, align: 'left' },
  firma: { header: 'Firma', minWidth: 120, align: 'center' },
  observacion: { header: 'Observación', minWidth: 200, align: 'left' },
};

const LABELS: Record<string, string> = {
  nro: 'N°',
  fecha: 'Fecha',
  dia: 'Día',
  codigo: 'Código',
  producto: 'Producto',
  nombre: 'Producto',
  umd: 'UMD',
  udm: 'UMD',
  movimiento: 'Movimiento',
  documento: 'Documento',
  tipo: 'Tipo',
  cantidad: 'Cantidad',
  entrada: 'Entrada',
  salida: 'Salida',
  saldo: 'Saldo',
  saldoResultante: 'Saldo resultante',
  costoUnitario: 'Costo unitario',
  costoTotal: 'Costo total',
  costoPromedioResultante: 'Costo promedio resultante',
  valor: 'Valor',
  descripcion: 'Descripción',
  nombreYApellido: 'Nombre y apellido',
  cargo: 'Cargo',
  firma: 'Firma',
  observacion: 'Observación',
};

const DATE_KEYS = new Set(['fecha', 'dia']);
const PAGE_SIZES = [10, 25, 50, 100];

function labelOf(key: string): string {
  if (LABELS[key]) return LABELS[key];
  const spaced = key.replace(/([a-z\d])([A-Z])/g, '$1 $2').toLowerCase();
  return spaced.charAt(0).toUpperCase() + spaced.slice(1);
}

@Component({
  selector: 'app-kardex-table',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="table-wrap rounded-md border border-neutral-300 bg-white">
      <table class="table w-full border-separate border-spacing-0">
        <thead>
          @for (headerGroup of table.getHeaderGroups(); track headerGroup.id) {
            <tr class="border-b border-neutral-300 bg-neutral-50/70">
              @for (header of headerGroup.headers; track header.id) {
                <th
                  class="p-2.5 text-xs font-semibold text-neutral-800 border-b border-neutral-300"
                  [style.left.px]="isSticky(header.column.id) ? getStickyLeft(header.column.id) : null"
                  [style.width.px]="getColumnWidth(header.column.id)"
                  [style.min-width.px]="getColumnMinWidth(header.column.id)"
                  [class.sticky]="isSticky(header.column.id)"
                  [class.bg-white]="isSticky(header.column.id)"
                  [class.z-20]="isSticky(header.column.id)"
                  [class.border-r-2]="isLastSticky(header.column.id)"
                  [class.border-r-neutral-300]="isLastSticky(header.column.id)"
                  [class.text-right]="isRight(header.column.id)"
                  [class.text-center]="isCenter(header.column.id)"
                >
                  {{ header.column.columnDef.header }}
                </th>
              }
            </tr>
          }
        </thead>
        <tbody>
          @for (row of table.getRowModel().rows; track row.id) {
            <tr class="hover:bg-neutral-50/50 transition-colors">
              @for (cell of row.getAllCells(); track cell.id) {
                <td
                  class="p-2.5 text-xs text-neutral-800 border-b border-neutral-200"
                  [style.left.px]="isSticky(cell.column.id) ? getStickyLeft(cell.column.id) : null"
                  [style.width.px]="getColumnWidth(cell.column.id)"
                  [style.min-width.px]="getColumnMinWidth(cell.column.id)"
                  [class.sticky]="isSticky(cell.column.id)"
                  [class.bg-white]="isSticky(cell.column.id)"
                  [class.z-10]="isSticky(cell.column.id)"
                  [class.border-r-2]="isLastSticky(cell.column.id)"
                  [class.border-r-neutral-300]="isLastSticky(cell.column.id)"
                  [class.font-bold]="isBold(cell.column.id)"
                  [class.text-neutral-900]="isBold(cell.column.id)"
                  [class.text-right]="isRight(cell.column.id)"
                  [class.text-center]="isCenter(cell.column.id)"
                >
                  {{ format(cell.column.id, cell.getValue()) }}
                </td>
              }
            </tr>
          } @empty {
            <tr>
              <td [attr.colspan]="columns().length || 1" class="text-center p-6 text-neutral-500">
                Sin resultados
              </td>
            </tr>
          }
        </tbody>
      </table>
    </div>

    <div class="mt-4 flex flex-wrap items-center justify-between gap-3 text-xs text-neutral-600">
      <span>{{ summary() }}</span>
      @if (paged()) {
        <div class="flex flex-wrap items-center gap-2">
          <label for="kardex-page-size">Filas</label>
          <select id="kardex-page-size" class="input w-20" [value]="pageSize()" (change)="changePageSize($event)">
            @for (size of pageSizes; track size) {
              <option [value]="size" [selected]="size === pageSize()">{{ size }}</option>
            }
          </select>
          <button type="button" class="btn-pill btn-pill-outline" [disabled]="!table.getCanPreviousPage() || loading()" (click)="table.previousPage()">Anterior</button>
          <span>Página {{ pageIndex() + 1 }} de {{ table.getPageCount() || 1 }}</span>
          <button type="button" class="btn-pill btn-pill-outline" [disabled]="!table.getCanNextPage() || loading()" (click)="table.nextPage()">Siguiente</button>
        </div>
      }
    </div>
  `,
})
export class KardexTable {
  readonly rows = input.required<Row[]>();
  readonly total = input.required<number>();
  readonly pageIndex = input(0);
  readonly pageSize = input(10);
  readonly paged = input(true);
  readonly loading = input(false);
  readonly reportKind = input<KardexKind>('fisico');
  readonly paginationChange = output<PaginationState>();

  protected readonly pageSizes = PAGE_SIZES;

  protected readonly processedRows = computed<KardexTableRow[]>(() => {
    const rawRows = this.rows();
    const kind = this.reportKind();
    const offset = this.pageIndex() * this.pageSize();

    if (kind === 'fisico') {
      return rawRows.map((r, idx) => {
        let entrada: unknown = r['entrada'];
        let salida: unknown = r['salida'];

        if (entrada === undefined && salida === undefined) {
          const nat = r['naturaleza'] ?? r['tipo'];
          const isEntrada = nat === 1 || nat === 'Entrada' || String(nat ?? '').toLowerCase().includes('entrada');
          const isSalida = nat === 2 || nat === 'Salida' || String(nat ?? '').toLowerCase().includes('salida');
          const cant = r['cantidad'] as number | undefined;
          if (isEntrada) entrada = cant;
          else if (isSalida) salida = cant;
        }

        return {
          nro: offset + idx + 1,
          fecha: r['fecha'] ?? r['dia'] ?? '',
          codigo: r['codigo'] ?? '',
          producto: r['producto'] ?? r['nombre'] ?? '',
          entrada: entrada !== undefined && entrada !== null && entrada !== 0 ? entrada : null,
          salida: salida !== undefined && salida !== null && salida !== 0 ? salida : null,
          saldo: r['saldo'] ?? r['saldoResultante'] ?? 0,
          descripcion: r['descripcion'] ?? r['documento'] ?? '',
          nombreYApellido: r['nombreYApellido'] ?? r['creadoPor'] ?? '',
          cargo: r['cargo'] ?? 'Almacenero',
          firma: r['firma'] ?? 'Conforme',
          observacion: r['observacion'] ?? 'Sin observaciones',
        };
      });
    }

    // Reporte valorizado: agregamos N° y excluimos productoId
    return rawRows.map((r, idx) => {
      const mapped: KardexTableRow = { nro: offset + idx + 1 };
      for (const [key, val] of Object.entries(r)) {
        if (key.toLowerCase() === 'productoid' || key.toLowerCase() === 'idproducto' || key.toLowerCase() === 'almacenid') {
          continue;
        }
        mapped[key] = val;
      }
      return mapped;
    });
  });

  protected readonly columns = computed<ColumnDef<typeof features, KardexTableRow>[]>(
    () => {
      const kind = this.reportKind();
      if (kind === 'fisico') {
        return Object.keys(FISICO_CONFIGS).map((key) => ({
          accessorKey: key,
          header: FISICO_CONFIGS[key].header,
        }));
      }

      // Para valorizado:
      const firstRow = this.processedRows()[0] ?? {};
      const keys = Object.keys(firstRow);
      return keys.map((key) => ({
        accessorKey: key,
        header: labelOf(key),
      }));
    },
    {
      equal: (a, b) =>
        a.length === b.length &&
        a.every((col, index) => col.id === b[index].id && col.header === b[index].header),
    },
  );

  protected readonly summary = computed(() => {
    const total = this.total();
    if (!total) return '0 registros';
    if (!this.paged()) return `${total} registros`;
    const from = this.pageIndex() * this.pageSize() + 1;
    const to = Math.min(total, from + this.processedRows().length - 1);
    return `Mostrando ${from}–${to} de ${total}`;
  });

  protected readonly table = injectTable(() => ({
    features,
    columns: this.columns(),
    data: this.processedRows(),
    manualPagination: true,
    rowCount: this.total(),
    state: { pagination: { pageIndex: this.pageIndex(), pageSize: this.pageSize() } },
    onPaginationChange: (updater: Updater<PaginationState>) => {
      const current = { pageIndex: this.pageIndex(), pageSize: this.pageSize() };
      this.paginationChange.emit(typeof updater === 'function' ? updater(current) : updater);
    },
  }));

  protected isSticky(key: string): boolean {
    return this.reportKind() === 'fisico' && !!FISICO_CONFIGS[key]?.sticky;
  }

  protected getStickyLeft(key: string): number {
    return FISICO_CONFIGS[key]?.stickyLeft ?? 0;
  }

  protected getColumnWidth(key: string): number | null {
    if (this.reportKind() === 'fisico') {
      return FISICO_CONFIGS[key]?.width ?? null;
    }
    if (key === 'nro') return 55;
    return null;
  }

  protected getColumnMinWidth(key: string): number | null {
    if (this.reportKind() === 'fisico') {
      return FISICO_CONFIGS[key]?.minWidth ?? null;
    }
    if (key === 'nro') return 55;
    return null;
  }

  protected isLastSticky(key: string): boolean {
    return this.reportKind() === 'fisico' && !!FISICO_CONFIGS[key]?.isLastSticky;
  }

  protected isBold(key: string): boolean {
    return (this.reportKind() === 'fisico' && !!FISICO_CONFIGS[key]?.bold) || key === 'saldo';
  }

  protected isRight(key: string): boolean {
    if (this.reportKind() === 'fisico') {
      return FISICO_CONFIGS[key]?.align === 'right';
    }
    return this.isNumeric(key) && key !== 'nro';
  }

  protected isCenter(key: string): boolean {
    if (this.reportKind() === 'fisico') {
      return FISICO_CONFIGS[key]?.align === 'center';
    }
    return key === 'nro';
  }

  protected isNumeric(key: string): boolean {
    const value = this.processedRows()[0]?.[key];
    return typeof value === 'number' && key !== 'productoId' && key !== 'almacenId' && key !== 'nro';
  }

  protected format(key: string, value: unknown): string {
    if (key === 'nro') return String(value ?? '');

    if (key === 'entrada' || key === 'salida') {
      if (value === null || value === undefined || value === '' || value === 0) {
        return '----';
      }
      return typeof value === 'number'
        ? value.toLocaleString('es-PE', { maximumFractionDigits: 4 })
        : String(value);
    }

    if (key === 'saldo' || key === 'saldoResultante') {
      const num = Number(value ?? 0);
      return num.toLocaleString('es-PE', { maximumFractionDigits: 4 });
    }

    if (value === null || value === undefined) return '—';
    if (DATE_KEYS.has(key)) return formatDate(value);
    if (typeof value === 'number' && key !== 'productoId' && key !== 'almacenId') {
      return value.toLocaleString('es-PE', { maximumFractionDigits: 4 });
    }
    return String(value);
  }

  protected changePageSize(event: Event): void {
    this.paginationChange.emit({ pageIndex: 0, pageSize: Number((event.target as HTMLSelectElement).value) });
  }
}
