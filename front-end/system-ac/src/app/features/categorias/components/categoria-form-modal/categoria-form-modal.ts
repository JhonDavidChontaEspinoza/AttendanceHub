import {
  ChangeDetectionStrategy,
  Component,
  OnInit,
  input,
  output,
  signal,
} from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Categoria, SaveCategoriaPayload } from '../../models/categoria.model';

@Component({
  selector: 'app-categoria-form-modal',
  imports: [ReactiveFormsModule],
  templateUrl: './categoria-form-modal.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CategoriaFormModal implements OnInit {
  readonly categoria = input<Categoria | null>(null);
  readonly busy = input<boolean>(false);
  readonly serverError = input<string | null>(null);

  readonly saveSubmitted = output<SaveCategoriaPayload>();
  readonly cancelled = output<void>();

  protected readonly localError = signal<string | null>(null);

  protected readonly form = new FormGroup({
    nombre: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    descripcion: new FormControl('', { nonNullable: true }),
  });

  ngOnInit(): void {
    const current = this.categoria();
    if (current) {
      this.form.patchValue({
        nombre: current.nombre,
        descripcion: current.descripcion ?? '',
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
      descripcion: raw.descripcion.trim() || null,
    });
  }
}
