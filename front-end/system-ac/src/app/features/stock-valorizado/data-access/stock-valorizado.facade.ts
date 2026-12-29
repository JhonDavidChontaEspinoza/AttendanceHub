import { Injectable, computed, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';
import * as XLSX from 'xlsx';
import { MasterDataService } from '../../maestros/master-data.service';
import { SelectOption } from '../../../shared';
import { StockValorizadoItem } from '../models/stock-valorizado.model';
import { StockValorizadoHttpRepository } from './stock-valorizado-http.repository';

@Injectable({ providedIn: 'root' })
export class StockValorizadoFacade {
  private readonly repository = inject(StockValorizadoHttpRepository);
  private readonly masterData = inject(MasterDataService);

  readonly warehouses = this.masterData.list('almacenes');

  readonly almacenOptions = computed<SelectOption<number>[]>(() =>
    this.warehouses().map((w) => ({
      value: w['id'] as number,
      label: String(w['nombre'] ?? `Almacén #${w['id']}`),
    }))
  );

  readonly filterAlmacenId = signal<number | null>(null);
  readonly searchTerm = signal<string>('');

  readonly items = signal<StockValorizadoItem[]>([]);
  readonly totalValorizado = signal<number>(0);
  readonly totalStock = signal<number>(0);
  readonly totalProductos = signal<number>(0);
  readonly loading = signal<boolean>(false);
  readonly error = signal<string | null>(null);

  load(): void {
    this.loading.set(true);
    this.error.set(null);

    this.repository
      .getStockValorizado({
        almacenId: this.filterAlmacenId(),
        search: this.searchTerm(),
      })
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (res) => {
          this.items.set(res.items ?? []);
          this.totalValorizado.set(res.totalValorizadoGlobal ?? 0);
          this.totalStock.set(res.totalStockGlobal ?? 0);
          this.totalProductos.set(res.totalProductos ?? (res.items?.length ?? 0));
        },
        error: (err: unknown) => {
          this.items.set([]);
          this.error.set(
            err instanceof Error
              ? err.message
              : 'No se pudo cargar el reporte de stock valorizado.'
          );
        },
      });
  }

  setAlmacen(id: number | null): void {
    this.filterAlmacenId.set(id);
    this.load();
  }

  setSearch(term: string): void {
    this.searchTerm.set(term);
    this.load();
  }

  exportToExcel(): void {
    const list = this.items();
    if (!list.length) return;

    const rows = list.map((item) => ({
      CODIGO: item.codigo,
      DESCRIPCIÓN: item.descripcion,
      UDM: item.udm,
      'Stock Físico': item.stockFisico,
      COSTO: item.costoUnitario,
      'TOTAL COSTO VALORIZADO': item.totalCostoValorizado,
    }));

    const worksheet = XLSX.utils.json_to_sheet(rows);
    const workbook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(workbook, worksheet, 'Stock Valorizado');

    XLSX.writeFile(workbook, 'Inventario-Stock-Valorizado.xlsx');
  }
}
