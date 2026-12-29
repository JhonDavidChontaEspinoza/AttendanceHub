import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';
import { ChangeDetectionStrategy, Component, inject } from '@angular/core';

export interface ConfirmDialogData {
  title: string;
  message: string;
  confirmLabel: string;
}

@Component({
  selector: 'app-confirm-dialog',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <section class="modal" role="alertdialog" aria-labelledby="confirm-title" aria-describedby="confirm-message">
      <div class="flex items-center justify-between gap-3">
        <h2 id="confirm-title" class="text-lg!">{{ data.title }}</h2>
        <button type="button" class="icon-btn" aria-label="Cerrar" (click)="ref.close(false)">✕</button>
      </div>
      <p id="confirm-message" class="mt-3 text-sm text-neutral-600">{{ data.message }}</p>
      <div class="mt-5 flex justify-end gap-2">
        <button type="button" class="btn-pill btn-pill-outline" (click)="ref.close(false)">Cancelar</button>
        <button type="button" class="btn-pill btn-pill-dark" cdkFocusInitial (click)="ref.close(true)">{{ data.confirmLabel }}</button>
      </div>
    </section>
  `,
})
export class ConfirmDialog {
  protected readonly data = inject<ConfirmDialogData>(DIALOG_DATA);
  protected readonly ref = inject<DialogRef<boolean>>(DialogRef);
}
