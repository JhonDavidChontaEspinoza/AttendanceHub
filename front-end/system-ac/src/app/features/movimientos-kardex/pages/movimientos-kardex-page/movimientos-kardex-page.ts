import { ChangeDetectionStrategy, Component, OnInit, inject } from '@angular/core';
import type { PaginationState } from '@tanstack/angular-table';
import { AutocompleteComponent, DatePickerComponent, SelectComponent } from '../../../../shared';
import { KardexTable } from '../../components/kardex-table/kardex-table';
import { PeriodoCierrePanel } from '../../components/periodo-cierre-panel/periodo-cierre-panel';
import { MovimientoKardexFacade } from '../../data-access/movimiento-kardex.facade';
import { KardexKind, MovementKind, MovementLine, OperationsTab } from '../../models/movimiento-kardex.model';

@Component({
  selector: 'app-movimientos-kardex-page',
  imports: [KardexTable, PeriodoCierrePanel, SelectComponent, DatePickerComponent, AutocompleteComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './movimientos-kardex-page.html',
})
export class MovimientosKardexPage implements OnInit {
  protected readonly facade = inject(MovimientoKardexFacade);

  protected readonly activeTab = this.facade.activeTab;
  protected readonly movementKindOptions = this.facade.movementKindOptions;
  protected readonly reportKindOptions = this.facade.reportKindOptions;
  protected readonly warehouseOptions = this.facade.warehouseOptions;
  protected readonly productOptions = this.facade.productOptions;
  protected readonly productSearching = this.facade.productSearching;
  protected readonly movementKind = this.facade.movementKind;
  protected readonly movementDate = this.facade.movementDate;
  protected readonly warehouseId = this.facade.warehouseId;
  protected readonly destinationWarehouseId = this.facade.destinationWarehouseId;
  protected readonly document = this.facade.document;
  protected readonly isAdjustmentEntry = this.facade.isAdjustmentEntry;
  protected readonly movementLines = this.facade.movementLines;
  protected readonly movementError = this.facade.movementError;
  protected readonly movementSuccess = this.facade.movementSuccess;
  protected readonly movementSaving = this.facade.movementSaving;

  protected readonly filterWarehouseId = this.facade.filterWarehouseId;
  protected readonly filterProductId = this.facade.filterProductId;
  protected readonly filterFrom = this.facade.filterFrom;
  protected readonly filterTo = this.facade.filterTo;
  protected readonly reportKind = this.facade.reportKind;
  protected readonly reportRows = this.facade.reportRows;
  protected readonly reportTotal = this.facade.reportTotal;
  protected readonly reportPaged = this.facade.reportPaged;
  protected readonly reportPageIndex = this.facade.reportPageIndex;
  protected readonly reportPageSize = this.facade.reportPageSize;
  protected readonly reportError = this.facade.reportError;
  protected readonly reportLoading = this.facade.reportLoading;

  protected readonly periodYear = this.facade.periodYear;
  protected readonly periodMonth = this.facade.periodMonth;
  protected readonly periodMessage = this.facade.periodMessage;
  protected readonly periodError = this.facade.periodError;

  ngOnInit(): void {
    this.facade.loadInitialData();
  }

  protected selectTab(tab: OperationsTab): void {
    this.facade.selectTab(tab);
  }

  protected onTabKeydown(event: KeyboardEvent): void {
    const tabs = Array.from(
      (event.currentTarget as HTMLElement).querySelectorAll<HTMLButtonElement>('[role="tab"]'),
    );
    const currentIndex = tabs.findIndex((tab) => tab.getAttribute('aria-selected') === 'true');
    let nextIndex: number;
    switch (event.key) {
      case 'ArrowRight':
        nextIndex = (currentIndex + 1) % tabs.length;
        break;
      case 'ArrowLeft':
        nextIndex = (currentIndex - 1 + tabs.length) % tabs.length;
        break;
      case 'Home':
        nextIndex = 0;
        break;
      case 'End':
        nextIndex = tabs.length - 1;
        break;
      default:
        return;
    }
    event.preventDefault();
    tabs[nextIndex].click();
    tabs[nextIndex].focus();
  }

  protected onMovementKindChange(kind: MovementKind | null): void {
    this.facade.onMovementKindChange(kind);
  }

  protected onReportKindChange(kind: KardexKind | null): void {
    this.facade.onReportKindChange(kind);
  }

  protected onFilterFromChange(date: string | null): void {
    this.facade.onFilterFromChange(date);
  }

  protected onFilterToChange(date: string | null): void {
    this.facade.onFilterToChange(date);
  }

  protected updateLineProductId(id: number, productId: number | null): void {
    this.facade.updateLineProductId(id, productId);
  }

  protected onProductSearch(query: string): void {
    this.facade.onProductSearch(query);
  }

  protected setMovementDate(event: Event): void {
    this.movementDate.set((event.target as HTMLInputElement).value);
  }

  protected setDocument(event: Event): void {
    this.document.set((event.target as HTMLInputElement).value);
  }

  protected setAdjustmentDirection(event: Event): void {
    this.isAdjustmentEntry.set((event.target as HTMLInputElement).checked);
  }

  protected updateMovementLine(id: number, field: keyof Omit<MovementLine, 'id'>, event: Event): void {
    const input = event.target as HTMLInputElement | HTMLSelectElement;
    const raw = input.value;
    const value = raw === '' ? null : Number(raw);
    this.facade.updateMovementLine(id, field, value);
  }

  protected addMovementLine(): void {
    this.facade.addMovementLine();
  }

  protected removeMovementLine(id: number): void {
    this.facade.removeMovementLine(id);
  }

  protected saveMovement(): void {
    this.facade.saveMovement();
  }

  protected loadReport(): void {
    this.facade.loadReport();
  }

  protected changeReportPage(pagination: PaginationState): void {
    this.facade.changeReportPage(pagination);
  }

  protected setPeriodYear(year: number): void {
    this.facade.setPeriod('year', year);
  }

  protected setPeriodMonth(month: number): void {
    this.facade.setPeriod('month', month);
  }

  protected closePeriod(): void {
    this.facade.closePeriod();
  }
}
