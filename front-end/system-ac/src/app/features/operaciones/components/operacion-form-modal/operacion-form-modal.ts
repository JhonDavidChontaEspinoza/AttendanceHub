import {
  ChangeDetectionStrategy,
  Component,
  OnInit,
  input,
  output,
  signal,
} from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Operacion, SaveOperacionPayload } from '../../models/operacion.model';

@Component({
  selector: 'app-operacion-form-modal',
  imports: [ReactiveFormsModule],
  templateUrl: './operacion-form-modal.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class OperacionFormModal implements OnInit {
  readonly operacion = input<Operacion | null>(null);
  readonly busy = input<boolean>(false);
  readonly serverError = input<string | null>(null);

  readonly saveSubmitted = output<SaveOperacionPayload>();
  readonly cancelled = output<void>();

  protected readonly localError = signal<string | null>(null);

  protected readonly form = new FormGroup({
    codigo: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    nombre: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
  });

  ngOnInit(): void {
    const current = this.operacion();
    if (current) {
      this.form.patchValue({
        codigo: current.codigo,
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
      codigo: raw.codigo.trim(),
      nombre: raw.nombre.trim(),
    });
  }
}
