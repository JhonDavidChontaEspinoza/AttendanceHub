import {
  ChangeDetectionStrategy,
  Component,
  OnInit,
  input,
  output,
  signal,
} from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { LucideDynamicIcon } from '@lucide/angular';
import { Rol, SaveRolFormValue } from '../../models/rol.model';

@Component({
  selector: 'app-rol-form-modal',
  imports: [ReactiveFormsModule, LucideDynamicIcon],
  templateUrl: './rol-form-modal.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RolFormModal implements OnInit {
  readonly rol = input<Rol | null>(null);
  readonly busy = input<boolean>(false);
  readonly serverError = input<string | null>(null);

  readonly saveSubmitted = output<SaveRolFormValue>();
  readonly cancelled = output<void>();

  protected readonly localError = signal<string | null>(null);

  protected readonly form = new FormGroup({
    keyName: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(3)],
    }),
    esName: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required],
    }),
    enName: new FormControl('', { nonNullable: true }),
  });

  ngOnInit(): void {
    const current = this.rol();
    if (current) {
      this.form.patchValue({
        keyName: current.keyName,
        esName: current.name,
        enName: '',
      });
    }
  }

  protected submit(): void {
    this.localError.set(null);
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.localError.set(this.firstValidationMessage());
      return;
    }

    const raw = this.form.getRawValue();
    this.saveSubmitted.emit({
      keyName: raw.keyName.trim(),
      esName: raw.esName.trim(),
      enName: raw.enName.trim(),
    });
  }

  private firstValidationMessage(): string {
    const { keyName, esName } = this.form.controls;
    if (keyName.hasError('required')) return 'El nombre clave del rol es requerido.';
    if (keyName.hasError('minlength')) return 'El nombre clave del rol debe tener al menos 3 caracteres.';
    if (esName.hasError('required')) return 'El nombre visible en español es requerido.';
    return 'Completa los campos obligatorios.';
  }
}
