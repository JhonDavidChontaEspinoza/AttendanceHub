import {
  ChangeDetectionStrategy,
  Component,
  OnInit,
  input,
  output,
  signal,
} from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { SelectComponent, SelectOption } from '../../../../shared';
import { Producto, SaveProductoPayload } from '../../models/producto.model';

@Component({
  selector: 'app-producto-form-modal',
  imports: [ReactiveFormsModule, SelectComponent],
  templateUrl: './producto-form-modal.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProductoFormModal implements OnInit {
  readonly producto = input<Producto | null>(null);
  readonly unidadMedidaOptions = input.required<SelectOption<number>[]>();
  readonly categoriaOptions = input.required<SelectOption<number>[]>();
  readonly busy = input<boolean>(false);
  readonly serverError = input<string | null>(null);

  readonly saveSubmitted = output<SaveProductoPayload>();
  readonly cancelled = output<void>();

  protected readonly localError = signal<string | null>(null);

  protected readonly form = new FormGroup({
    codigo: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    nombre: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    unidadMedidaId: new FormControl<number | null>(null, { validators: [Validators.required] }),
    categoriaId: new FormControl<number | null>(null, { validators: [Validators.required] }),
    precio: new FormControl<number | string>('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
  });

  ngOnInit(): void {
    const current = this.producto();
    if (current) {
      this.form.patchValue({
        codigo: current.codigo,
        nombre: current.nombre,
        unidadMedidaId: current.unidadMedidaId,
        categoriaId: current.categoriaId,
        precio: current.precio,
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
      unidadMedidaId: Number(raw.unidadMedidaId),
      categoriaId: Number(raw.categoriaId),
      precio: Number(raw.precio),
    });
  }
}
