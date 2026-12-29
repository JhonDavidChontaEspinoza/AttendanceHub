import {
  ChangeDetectionStrategy,
  Component,
  OnInit,
  input,
  output,
  signal,
} from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import {
  Empleado,
  SaveEmpleadoPayload,
  TipoDocumentoIdentidad,
} from '../../models/empleado.model';

@Component({
  selector: 'app-empleado-form-modal',
  imports: [ReactiveFormsModule],
  templateUrl: './empleado-form-modal.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EmpleadoFormModal implements OnInit {
  readonly empleado = input<Empleado | null>(null);
  readonly busy = input<boolean>(false);
  readonly serverError = input<string | null>(null);

  readonly saveSubmitted = output<SaveEmpleadoPayload>();
  readonly cancelled = output<void>();

  protected readonly localError = signal<string | null>(null);

  protected readonly form = new FormGroup({
    tipoDocumento: new FormControl<TipoDocumentoIdentidad>(1, { nonNullable: true }),
    numeroDocumento: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(20)],
    }),
    codigoRfid: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(64)],
    }),
    nombres: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(120)],
    }),
    apellidos: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(120)],
    }),
    cargo: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(100)],
    }),
  });

  ngOnInit(): void {
    const current = this.empleado();
    if (current) {
      this.form.patchValue({
        tipoDocumento: current.tipoDocumento,
        numeroDocumento: current.numeroDocumento,
        codigoRfid: current.codigoRfid ?? '',
        nombres: current.nombres,
        apellidos: current.apellidos,
        cargo: current.cargo ?? '',
      });
    }
  }

  protected onRfidEnter(event: Event): void {
    // Evita enviar el modal al escanear la tarjeta RFID con Enter para enrolarla.
    event.preventDefault();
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
      tipoDocumento: Number(raw.tipoDocumento) as TipoDocumentoIdentidad,
      numeroDocumento: raw.numeroDocumento.trim(),
      codigoRfid: raw.codigoRfid.trim() || null,
      nombres: raw.nombres.trim(),
      apellidos: raw.apellidos.trim(),
      cargo: raw.cargo.trim() || null,
      operacionId: this.empleado()?.operacionId ?? null,
    });
  }
}
