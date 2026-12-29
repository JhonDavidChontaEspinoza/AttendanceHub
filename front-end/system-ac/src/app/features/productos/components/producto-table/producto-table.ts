import { ChangeDetectionStrategy, Component, computed, input, output, signal } from '@angular/core';
import {
  ColumnDef,
  PaginationState,
  Updater,
  createPaginatedRowModel,
  injectTable,
  rowPaginationFeature,
  tableFeatures,
} from '@tanstack/angular-table';
import { Producto } from '../../models/producto.model';

const features = tableFeatures({
  rowPaginationFeature,
  paginatedRowModel: createPaginatedRowModel(),
});
const PAGE_SIZES = [10, 25, 50, 100];

@Component({
  selector: 'app-producto-table',
  templateUrl: './producto-table.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProductoTable {
  readonly productos = input.required<Producto[]>();
  readonly total = input<number>();
  readonly pageIndex = input<number>(0);
  readonly pageSize = input<number>(10);
  readonly loading = input<boolean>(false);
  readonly canEdit = input<boolean>(false);
  readonly canDelete = input<boolean>(false);

  readonly editRequested = output<Producto>();
  readonly deleteRequested = output<Producto>();
  readonly paginationChange = output<PaginationState>();

  protected readonly pageSizes = PAGE_SIZES;
  protected readonly clientPagination = signal<PaginationState>({ pageIndex: 0, pageSize: 10 });

  protected readonly isServerPaged = computed(() => this.total() !== undefined);
  protected readonly effectiveTotal = computed(() => this.total() ?? this.productos().length);

  protected readonly effectivePagination = computed<PaginationState>(() => {
    if (this.isServerPaged()) {
      return { pageIndex: this.pageIndex(), pageSize: this.pageSize() };
    }
    return this.clientPagination();
  });

  protected readonly columns = computed<ColumnDef<typeof features, Producto>[]>(() => {
    const cols: ColumnDef<typeof features, Producto>[] = [
      { id: 'id', header: 'ID', accessorFn: (row) => row.id },
      { id: 'codigo', header: 'Código', accessorFn: (row) => row.codigo },
      { id: 'nombre', header: 'Nombre', accessorFn: (row) => row.nombre },
      { id: 'categoria', header: 'Categoría', accessorFn: (row) => row.categoria ?? '—' },
      { id: 'unidadMedida', header: 'UM', accessorFn: (row) => row.unidadMedida ?? '—' },
      { id: 'precio', header: 'Precio', accessorFn: (row) => row.precio },
    ];

    if (this.canEdit() || this.canDelete()) {
      cols.push({ id: 'acciones', header: 'Acciones' });
    }

    return cols;
  });

  protected readonly table = injectTable(() => ({
    features,
    columns: this.columns(),
    data: this.productos(),
    manualPagination: this.isServerPaged(),
    rowCount: this.effectiveTotal(),
    state: { pagination: this.effectivePagination() },
    onPaginationChange: (updater: Updater<PaginationState>) => {
      const current = this.effectivePagination();
      const next = typeof updater === 'function' ? updater(current) : updater;
      if (this.isServerPaged()) {
        this.paginationChange.emit(next);
      } else {
        this.clientPagination.set(next);
        this.paginationChange.emit(next);
      }
    },
  }));

  protected readonly summary = computed(() => {
    const total = this.effectiveTotal();
    if (!total) return '0 registros';
    const { pageIndex, pageSize } = this.effectivePagination();
    if (this.isServerPaged()) {
      const from = pageIndex * pageSize + 1;
      const to = Math.min(total, from + this.productos().length - 1);
      return `Mostrando ${from}–${to} de ${total}`;
    }
    const maxPageIndex = Math.max(0, Math.ceil(total / pageSize) - 1);
    const effectivePageIndex = Math.min(pageIndex, maxPageIndex);
    const from = effectivePageIndex * pageSize + 1;
    const to = Math.min(total, (effectivePageIndex + 1) * pageSize);
    return `Mostrando ${from}–${to} de ${total}`;
  });

  protected changePageSize(event: Event): void {
    const newSize = Number((event.target as HTMLSelectElement).value);
    if (this.isServerPaged()) {
      this.paginationChange.emit({ pageIndex: 0, pageSize: newSize });
    } else {
      this.clientPagination.set({ pageIndex: 0, pageSize: newSize });
      this.paginationChange.emit({ pageIndex: 0, pageSize: newSize });
    }
  }
}
