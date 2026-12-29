import {
  ChangeDetectionStrategy,
  Component,
  OnInit,
  input,
  output,
  signal,
} from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { DatePickerComponent, SelectComponent, SelectOption } from '../../../../shared';
import {
  PresupuestoRacion,
  SavePresupuestoRacionPayload,
} from '../../models/presupuesto-racion.model';

@Component({
  selector: 'app-presupuesto-racion-form-modal',
  imports: [ReactiveFormsModule, SelectComponent, DatePickerComponent],
  templateUrl: './presupuesto-racion-form-modal.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PresupuestoRacionFormModal implements OnInit {
  readonly presupuesto = input<PresupuestoRacion | null>(null);
  readonly operacionOptions = input.required<SelectOption<number>[]>();
  readonly tipoComidaOptions = input.required<SelectOption<number>[]>();
  readonly busy = input<boolean>(false);
  readonly serverError = input<string | null>(null);

  readonly saveSubmitted = output<SavePresupuestoRacionPayload>();
  readonly cancelled = output<void>();

  protected readonly localError = signal<string | null>(null);

  protected readonly form = new FormGroup({
    operacionId: new FormControl<number | null>(null, { validators: [Validators.required] }),
    tipoComidaId: new FormControl<number | null>(null, { validators: [Validators.required] }),
    monto: new FormControl<number | string>('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
    vigenteDesde: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    vigenteHasta: new FormControl('', { nonNullable: true }),
  });

  ngOnInit(): void {
    const current = this.presupuesto();
    if (current) {
      this.form.patchValue({
        operacionId: current.operacionId,
        tipoComidaId: current.tipoComidaId,
        monto: current.monto,
        vigenteDesde: current.vigenteDesde,
        vigenteHasta: current.vigenteHasta ?? '',
      });
    }
  }

  protected submit(): void {
    this.localError.set(null);
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.localError.set('Completa los campos obligatorios.');
      return;
    }

    const raw = this.form.getRawValue();
    this.saveSubmitted.emit({
      operacionId: Number(raw.operacionId),
      tipoComidaId: Number(raw.tipoComidaId),
      monto: Number(raw.monto),
      vigenteDesde: raw.vigenteDesde,
      vigenteHasta: raw.vigenteHasta.trim() || null,
    });
  }
}
