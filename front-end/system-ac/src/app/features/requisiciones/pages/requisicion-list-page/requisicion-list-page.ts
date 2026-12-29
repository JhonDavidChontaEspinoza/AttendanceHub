import { Dialog } from '@angular/cdk/dialog';
import { ChangeDetectionStrategy, Component, OnInit, inject, signal } from '@angular/core';
import { DomSanitizer, SafeResourceUrl } from '@angular/platform-browser';
import { ConfirmDialog, ConfirmDialogData } from '../../../../shared/confirm-dialog';
import { AutocompleteComponent, DatePickerComponent, SelectComponent } from '../../../../shared';
import { RequisicionPdfModal } from '../../components/requisicion-pdf-modal/requisicion-pdf-modal';
import { RequisicionTable } from '../../components/requisicion-table/requisicion-table';
import { RequisicionFacade } from '../../data-access/requisicion.facade';
import { IngredientLine, MealKey, RequisitionStatusAction, Row } from '../../models/requisicion.model';
import { buildRequisitionPdf } from '../../utils/requisition-report';

@Component({
  selector: 'app-requisicion-list-page',
  imports: [SelectComponent, AutocompleteComponent, DatePickerComponent, RequisicionTable, RequisicionPdfModal],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './requisicion-list-page.html',
})
export class RequisicionListPage implements OnInit {
  protected readonly facade = inject(RequisicionFacade);
  private readonly sanitizer = inject(DomSanitizer);
  private readonly dialog = inject(Dialog);

  protected readonly pdfUrl = signal<SafeResourceUrl | null>(null);
  private pdfObjectUrl: string | null = null;

  protected readonly meals = this.facade.meals;
  protected readonly operationOptions = this.facade.operationOptions;
  protected readonly warehouseOptions = this.facade.warehouseOptions;
  protected readonly requisitionTypeOptions = this.facade.requisitionTypeOptions;
  protected readonly productOptions = this.facade.productOptions;
  protected readonly productSearching = this.facade.productSearching;
  protected readonly requisitions = this.facade.requisitions;
  protected readonly requisitionReport = this.facade.requisitionReport;
  protected readonly detailError = this.facade.detailError;
  protected readonly pageError = this.facade.pageError;
  protected readonly details = this.facade.details;
  protected readonly lines = this.facade.lines;
  protected readonly submitted = this.facade.submitted;
  protected readonly formOpen = this.facade.formOpen;
  protected readonly saving = this.facade.saving;
  protected readonly successMessage = this.facade.successMessage;
  protected readonly summaries = this.facade.summaries;
  protected readonly totalCost = this.facade.totalCost;
  protected readonly validationErrors = this.facade.validationErrors;

  ngOnInit(): void {
    this.facade.loadInitialData();
  }

  protected onOperationChange(id: number | null): void {
    this.facade.onOperationChange(id);
  }

  protected onWarehouseChange(id: number | null): void {
    this.facade.onWarehouseChange(id);
  }

  protected onRequisitionTypeChange(type: number | null): void {
    this.facade.onRequisitionTypeChange(type);
  }

  protected onRequestDateChange(date: string | null): void {
    this.facade.onRequestDateChange(date);
  }

  protected onProductionDateChange(date: string | null): void {
    this.facade.onProductionDateChange(date);
  }

  protected onLineProductSelect(id: number, productId: number | null): void {
    this.facade.onLineProductSelect(id, productId);
  }

  protected onProductSearch(query: string): void {
    this.facade.onProductSearch(query);
  }

  protected updateServings(meal: MealKey, event: Event): void {
    this.facade.updateServings(meal, this.readNumber(event));
  }

  protected updateLineAmount(id: number, meal: MealKey, event: Event): void {
    this.facade.updateLineAmount(id, meal, this.readNumber(event));
  }

  protected addLine(): void {
    this.facade.addLine();
  }

  protected removeLine(id: number): void {
    this.facade.removeLine(id);
  }

  protected lineCost(line: IngredientLine, meal: MealKey): number {
    return this.facade.lineCost(line, meal);
  }

  protected lineQuantity(line: IngredientLine): number {
    return this.facade.lineQuantity(line);
  }

  protected lineTotal(line: IngredientLine): number {
    return this.facade.lineTotal(line);
  }

  protected openForm(): void {
    this.facade.openForm();
  }

  protected closeForm(): void {
    this.facade.closeForm();
  }

  protected save(): void {
    this.facade.save();
  }

  protected changeStatus(row: Row, action: RequisitionStatusAction): void {
    const id = Number(row['id']);
    if (!Number.isInteger(id)) {
      this.pageError.set('La requisición no contiene un identificador válido.');
      return;
    }
    if (action === 'anular') {
      this.facade.runStatusChange(id, action);
      return;
    }
    const verb = action === 'aprobar' ? 'aprobar' : 'despachar';
    const consequence =
      action === 'despachar' ? ' Se descontará el stock del almacén y no se podrá anular.' : '';
    this.dialog
      .open<boolean, ConfirmDialogData>(ConfirmDialog, {
        data: {
          title: `${action === 'aprobar' ? 'Aprobar' : 'Despachar'} requisición N.º ${id}`,
          message: `¿Seguro que deseas ${verb} la requisición N.º ${id}?${consequence}`,
          confirmLabel: action === 'aprobar' ? 'Aprobar' : 'Despachar',
        },
        backdropClass: 'modal-backdrop-cdk',
        disableClose: true,
      })
      .closed.subscribe((confirmed) => {
        if (confirmed) this.facade.runStatusChange(id, action);
      });
  }

  protected viewRequisition(row: Row): void {
    const id = Number(row['id']);
    if (!Number.isInteger(id)) {
      this.detailError.set('La requisición no contiene un identificador válido.');
      return;
    }
    this.closeRequisitionDetail();
    this.facade.fetchRequisitionReport(id, (report) => {
      buildRequisitionPdf(report)
        .then((blob) => {
          this.revokePdf();
          this.pdfObjectUrl = URL.createObjectURL(blob);
          this.pdfUrl.set(this.sanitizer.bypassSecurityTrustResourceUrl(this.pdfObjectUrl));
        })
        .catch(() => this.detailError.set('No se pudo generar el PDF.'));
    });
  }

  protected closeRequisitionDetail(): void {
    this.requisitionReport.set(null);
    this.pdfUrl.set(null);
    this.revokePdf();
    this.detailError.set('');
  }

  protected downloadPdf(): void {
    if (!this.pdfObjectUrl) return;
    const link = document.createElement('a');
    link.href = this.pdfObjectUrl;
    link.download = `requisicion-${this.requisitionReport()?.id ?? ''}.pdf`;
    link.click();
  }

  protected currency(value: number): string {
    return this.facade.currency(value);
  }

  private revokePdf(): void {
    if (this.pdfObjectUrl) URL.revokeObjectURL(this.pdfObjectUrl);
    this.pdfObjectUrl = null;
  }

  private readNumber(event: Event): number | null {
    const value = (event.target as HTMLInputElement).value;
    if (!value) return null;
    const parsed = Number(value);
    return Number.isFinite(parsed) ? parsed : null;
  }
}
