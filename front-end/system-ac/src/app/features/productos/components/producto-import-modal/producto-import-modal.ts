import { ChangeDetectionStrategy, Component, inject, output, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { apiErrorMessage } from '../../../../core/system-api.service';
import { ProductoFacade } from '../../data-access/producto.facade';
import { KardexImportParsedResult } from '../../models/producto.model';
import { parseKardexExcel } from '../../utils/kardex-import-parser';

@Component({
  selector: 'app-producto-import-modal',
  templateUrl: './producto-import-modal.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProductoImportModal {
  private readonly facade = inject(ProductoFacade);

  readonly closed = output<void>();

  protected readonly importParsing = signal(false);
  protected readonly importSaving = signal(false);
  protected readonly importError = signal<string | null>(null);
  protected readonly importSuccess = signal<string | null>(null);
  protected readonly importParsed = signal<KardexImportParsedResult | null>(null);
  protected readonly importDate = signal('2023-05-01');
  protected readonly importDocument = signal('KARDEX-INICIAL');

  protected async onFileSelected(event: Event): Promise<void> {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file) return;

    this.importError.set(null);
    this.importSuccess.set(null);
    this.importParsing.set(true);
    try {
      const parsed = await parseKardexExcel(file);
      if (parsed.fechaDetectada) {
        this.importDate.set(parsed.fechaDetectada);
      }
      this.importParsed.set(parsed);
    } catch (err) {
      this.importParsed.set(null);
      this.importError.set(
        err instanceof Error ? err.message : 'Error al procesar el archivo Excel.'
      );
    } finally {
      this.importParsing.set(false);
    }
  }

  protected setImportDate(event: Event): void {
    this.importDate.set((event.target as HTMLInputElement).value);
  }

  protected setImportDocument(event: Event): void {
    this.importDocument.set((event.target as HTMLInputElement).value);
  }

  protected executeImport(): void {
    const parsed = this.importParsed();
    if (!parsed || !parsed.items.length) {
      this.importError.set('No hay filas válidas para importar.');
      return;
    }

    this.importSaving.set(true);
    this.importError.set(null);
    this.importSuccess.set(null);

    const fechaIso = this.importDate()
      ? new Date(`${this.importDate()}T00:00:00`).toISOString()
      : new Date().toISOString();

    this.facade
      .importInitialKardex({
        fecha: fechaIso,
        documento: this.importDocument().trim() || 'KARDEX-INICIAL',
        items: parsed.items,
      })
      .pipe(finalize(() => this.importSaving.set(false)))
      .subscribe({
        next: (res) => {
          this.importSuccess.set(res.mensaje);
          setTimeout(() => {
            this.closed.emit();
          }, 2500);
        },
        error: (err: unknown) => {
          this.importError.set(apiErrorMessage(err));
        },
      });
  }
}
