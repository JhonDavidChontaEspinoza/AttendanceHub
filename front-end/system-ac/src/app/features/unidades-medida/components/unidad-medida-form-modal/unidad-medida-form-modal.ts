import {
  ChangeDetectionStrategy,
  Component,
  OnInit,
  input,
  output,
  signal,
} from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { SaveUnidadMedidaPayload, UnidadMedida } from '../../models/unidad-medida.model';

@Component({
  selector: 'app-unidad-medida-form-modal',
  imports: [ReactiveFormsModule],
  templateUrl: './unidad-medida-form-modal.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class UnidadMedidaFormModal implements OnInit {
  readonly unidad = input<UnidadMedida | null>(null);
  readonly busy = input<boolean>(false);
  readonly serverError = input<string | null>(null);

  readonly saveSubmitted = output<SaveUnidadMedidaPayload>();
  readonly cancelled = output<void>();

  protected readonly localError = signal<string | null>(null);

  protected readonly form = new FormGroup({
    codigoSunat: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    codigoComercial: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    nombre: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
  });

  ngOnInit(): void {
    const current = this.unidad();
    if (current) {
      this.form.patchValue({
        codigoSunat: current.codigoSunat,
        codigoComercial: current.codigoComercial,
        nombre: current.nombre,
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
      codigoSunat: raw.codigoSunat.trim(),
      codigoComercial: raw.codigoComercial.trim(),
      nombre: raw.nombre.trim(),
    });
  }
}
