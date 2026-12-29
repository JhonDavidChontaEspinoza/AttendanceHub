import { Injectable, computed, inject, signal } from '@angular/core';
import type { PaginationState } from '@tanstack/angular-table';
import { Subscription, finalize } from 'rxjs';
import { getCurrentMonthDateRange } from '../../../core/date-format';
import { Query, apiErrorMessage } from '../../../core/system-api.service';
import { MasterDataService, Row, apiRecords } from '../../maestros/master-data.service';
import { SelectOption } from '../../../shared';
import {
  KardexKind,
  MovementKind,
  MovementLine,
  OperationsTab,
  emptyMovementLine,
  localDateTime,
} from '../models/movimiento-kardex.model';
import { MovimientoKardexHttpRepository } from './movimiento-kardex-http.repository';

@Injectable({ providedIn: 'root' })
export class MovimientoKardexFacade {
  private readonly repository = inject(MovimientoKardexHttpRepository);
  private readonly data = inject(MasterDataService);
  private readonly productSearch = this.data.createProductSearch?.() ?? {
    searching: signal(false).asReadonly(),
    search: () => {},
  };

  readonly activeTab = signal<OperationsTab>('movements');
  readonly warehouses = this.data.list('almacenes');
  readonly products = this.data.list('productos');
  readonly productSearching = this.productSearch.searching;

  readonly movementKindOptions: SelectOption<MovementKind>[] = [
    { value: 'entrada', label: 'Entrada' },
    { value: 'ajuste', label: 'Ajuste' },
    { value: 'transferencia', label: 'Transferencia' },
  ];

  readonly reportKindOptions: SelectOption<KardexKind>[] = [
    { value: 'fisico', label: 'Kardex físico' },
    { value: 'valorizado', label: 'Kardex valorizado' },
  ];

  readonly warehouseOptions = computed<SelectOption<number>[]>(() =>
    this.warehouses().map((w) => ({ value: w['id'] as number, label: String(w['nombre']) })),
  );

  readonly productOptions = computed<SelectOption<number>[]>(() =>
    this.products().map((p) => ({ value: p['id'] as number, label: `${p['codigo']} - ${p['nombre']}` })),
  );

  readonly movementKind = signal<MovementKind>('entrada');
  readonly movementDate = signal(localDateTime());
  readonly warehouseId = signal<number | null>(null);
  readonly destinationWarehouseId = signal<number | null>(null);
  readonly document = signal('');
  readonly isAdjustmentEntry = signal(true);
  readonly movementLines = signal<MovementLine[]>([emptyMovementLine(1)]);
  readonly movementError = signal('');
  readonly movementSuccess = signal('');
  readonly movementSaving = signal(false);

  private readonly defaultDateRange = getCurrentMonthDateRange();
  readonly filterWarehouseId = signal<number | null>(null);
  readonly filterProductId = signal<number | null>(null);
  readonly filterFrom = signal(this.defaultDateRange.from);
  readonly filterTo = signal(this.defaultDateRange.to);
  readonly reportKind = signal<KardexKind>('fisico');
  readonly reportRows = signal<Row[] | null>(null);
  readonly reportTotal = signal(0);
  readonly reportPaged = signal(true);
  readonly reportPageIndex = signal(0);
  readonly reportPageSize = signal(10);
  private reportRequest?: Subscription;
  readonly reportError = signal('');
  readonly reportLoading = signal(false);

  readonly periodYear = signal(new Date().getFullYear());
  readonly periodMonth = signal(new Date().getMonth() + 1);
  readonly periodMessage = signal('');
  readonly periodError = signal('');

  loadInitialData(): void {
    this.data.loadAll().subscribe({
      error: (error: unknown) => this.movementError.set(apiErrorMessage(error)),
    });
  }

  onProductSearch(query: string): void {
    this.productSearch.search(query);
  }

  selectTab(tab: OperationsTab): void {
    this.activeTab.set(tab);
  }

  onMovementKindChange(kind: MovementKind | null): void {
    if (kind) {
      this.movementKind.set(kind);
      this.movementError.set('');
      this.movementSuccess.set('');
    }
  }

  onReportKindChange(kind: KardexKind | null): void {
    if (kind) {
      this.reportKind.set(kind);
      this.reportRequest?.unsubscribe();
      this.reportLoading.set(false);
      this.reportRows.set(null);
      this.reportError.set('');
      this.reportPageIndex.set(0);
    }
  }

  onFilterFromChange(date: string | null): void {
    this.filterFrom.set(date ?? '');
  }

  onFilterToChange(date: string | null): void {
    this.filterTo.set(date ?? '');
  }

  updateLineProductId(id: number, productId: number | null): void {
    this.movementLines.update((lines) =>
      lines.map((l) => (l.id === id ? { ...l, productId } : l)),
    );
  }

  updateMovementLine(id: number, field: keyof Omit<MovementLine, 'id'>, value: number | null): void {
    this.movementLines.update((lines) =>
      lines.map((line) => (line.id === id ? { ...line, [field]: value } : line)),
    );
  }

  addMovementLine(): void {
    const nextId = Math.max(0, ...this.movementLines().map((line) => line.id)) + 1;
    this.movementLines.update((lines) => [...lines, emptyMovementLine(nextId)]);
  }

  removeMovementLine(id: number): void {
    this.movementLines.update((lines) => lines.filter((line) => line.id !== id));
  }

  saveMovement(): void {
    this.movementError.set('');
    this.movementSuccess.set('');
    const kind = this.movementKind();
    const lines = this.movementLines();
    if (!this.movementDate() || !this.document().trim() || this.warehouseId() === null) {
      this.movementError.set('Completa la fecha, documento y almacén.');
      return;
    }
    if (kind === 'transferencia' && this.destinationWarehouseId() === null) {
      this.movementError.set('Selecciona el almacén de destino.');
      return;
    }
    if (
      kind === 'transferencia' &&
      this.warehouseId() === this.destinationWarehouseId()
    ) {
      this.movementError.set('El almacén de origen y destino deben ser distintos.');
      return;
    }
    if (
      !lines.length ||
      lines.some(
        (line) =>
          line.productId === null ||
          line.quantity === null ||
          !Number.isFinite(line.quantity) ||
          line.quantity <= 0 ||
          (kind !== 'transferencia' &&
            (line.unitCost === null || !Number.isFinite(line.unitCost) || line.unitCost < 0)),
      )
    ) {
      this.movementError.set('Agrega productos, cantidades mayores que cero y costos unitarios válidos cuando correspondan.');
      return;
    }

    const date = new Date(this.movementDate());
    if (Number.isNaN(date.getTime())) {
      this.movementError.set('La fecha del movimiento no es válida.');
      return;
    }
    const entryLines = lines.map((line) => ({
      productoId: line.productId,
      cantidad: line.quantity,
      costoUnitario: line.unitCost,
    }));
    const transferLines = lines.map((line) => ({
      productoId: line.productId,
      cantidad: line.quantity,
    }));
    const shared = {
      fecha: date.toISOString(),
      documento: this.document().trim(),
    };
    const request =
      kind === 'entrada'
        ? this.repository.registerEntry({ ...shared, almacenId: this.warehouseId(), lineas: entryLines })
        : kind === 'ajuste'
          ? this.repository.registerAdjustment({
              ...shared,
              almacenId: this.warehouseId(),
              esEntrada: this.isAdjustmentEntry(),
              lineas: entryLines,
            })
          : this.repository.registerTransfer({
              ...shared,
              almacenOrigenId: this.warehouseId(),
              almacenDestinoId: this.destinationWarehouseId(),
              lineas: transferLines,
            });

    this.movementSaving.set(true);
    request.pipe(finalize(() => this.movementSaving.set(false))).subscribe({
      next: () => {
        this.movementSuccess.set('El movimiento se registró correctamente.');
        this.document.set('');
        this.movementLines.set([emptyMovementLine(1)]);
      },
      error: (error: unknown) => this.movementError.set(apiErrorMessage(error)),
    });
  }

  loadReport(): void {
    this.fetchReport(0, this.reportPageSize());
  }

  changeReportPage(pagination: PaginationState): void {
    this.fetchReport(pagination.pageIndex, pagination.pageSize);
  }

  private fetchReport(pageIndex: number, pageSize: number): void {
    this.reportError.set('');
    const kind = this.reportKind();
    const paged = true;
    const filters = this.reportFilters();
    filters['page'] = pageIndex + 1;
    filters['pageSize'] = pageSize;
    this.reportRequest?.unsubscribe();
    this.reportLoading.set(true);
    this.reportRequest = this.repository
      .getKardex(kind, filters)
      .pipe(finalize(() => this.reportLoading.set(false)))
      .subscribe({
        next: (response) => {
          try {
            const rows = apiRecords(response, 'Kardex');
            const total = (response as { total?: unknown } | null)?.total;
            this.reportRows.set(rows);
            this.reportTotal.set(typeof total === 'number' ? total : rows.length);
            this.reportPaged.set(paged);
            this.reportPageIndex.set(pageIndex);
            this.reportPageSize.set(pageSize);
          } catch (error) {
            this.reportRows.set(null);
            this.reportError.set(error instanceof Error ? error.message : 'Respuesta de Kardex no válida.');
          }
        },
        error: (error: unknown) => this.reportError.set(apiErrorMessage(error)),
      });
  }

  setPeriod(field: 'year' | 'month', value: number): void {
    if (field === 'year') this.periodYear.set(value);
    else this.periodMonth.set(value);
  }

  closePeriod(): void {
    this.periodError.set('');
    this.periodMessage.set('');
    if (
      !Number.isInteger(this.periodYear()) ||
      this.periodYear() < 1 ||
      !Number.isInteger(this.periodMonth()) ||
      this.periodMonth() < 1 ||
      this.periodMonth() > 12
    ) {
      this.periodError.set('Ingresa un año y un mes válidos.');
      return;
    }
    this.repository.closePeriod(this.periodYear(), this.periodMonth()).subscribe({
      next: () => this.periodMessage.set('El periodo se cerró correctamente.'),
      error: (error: unknown) => this.periodError.set(apiErrorMessage(error)),
    });
  }

  private reportFilters(): Query {
    const from = this.filterFrom() ? new Date(`${this.filterFrom()}T00:00:00`).toISOString() : undefined;
    const to = this.filterTo() ? new Date(`${this.filterTo()}T23:59:59`).toISOString() : undefined;
    return {
      almacenId: this.filterWarehouseId(),
      productoId: this.filterProductId(),
      desde: from,
      hasta: to,
    };
  }
}
