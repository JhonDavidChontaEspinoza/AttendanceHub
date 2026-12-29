import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { SafeResourceUrl } from '@angular/platform-browser';
import { RequisitionReport } from '../../models/requisicion.model';

@Component({
  selector: 'app-requisicion-pdf-modal',
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './requisicion-pdf-modal.html',
})
export class RequisicionPdfModal {
  readonly report = input.required<RequisitionReport>();
  readonly pdfUrl = input<SafeResourceUrl | null>(null);
  readonly downloadRequested = output<void>();
  readonly closed = output<void>();
}
