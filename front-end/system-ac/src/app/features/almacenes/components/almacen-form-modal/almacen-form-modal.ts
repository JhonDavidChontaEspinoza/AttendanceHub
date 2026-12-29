import {
  ChangeDetectionStrategy,
  Component,
  OnInit,
  input,
  output,
  signal,
} from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Almacen, SaveAlmacenPayload } from '../../models/almacen.model';

@Component({
  selector: 'app-almacen-form-modal',
  imports: [ReactiveFormsModule],
  templateUrl: './almacen-form-modal.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AlmacenFormModal implements OnInit {
  readonly almacen = input<Almacen | null>(null);
  readonly busy = input<boolean>(false);
  readonly serverError = input<string | null>(null);

  readonly saveSubmitted = output<SaveAlmacenPayload>();
  readonly cancelled = output<void>();

  protected readonly localError = signal<string | null>(null);

  protected readonly form = new FormGroup({
    nombre: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    codigoSunat: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
  });

  ngOnInit(): void {
    const current = this.almacen();
    if (current) {
      this.form.patchValue({
        nombre: current.nombre,
        codigoSunat: current.codigoSunat,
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
      nombre: raw.nombre.trim(),
      codigoSunat: raw.codigoSunat.trim(),
    });
  }
}
