import {
  ChangeDetectionStrategy,
  Component,
  OnInit,
  input,
  output,
  signal,
} from '@angular/core';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { LucideDynamicIcon } from '@lucide/angular';
import { RoleCatalogItem, SaveUsuarioFormValue, Usuario } from '../../models/usuario.model';

function optionalMinLength(min: number) {
  return (control: AbstractControl<string>): ValidationErrors | null => {
    const val = control.value;
    if (!val) return null;
    return val.length >= min ? null : { minlength: { requiredLength: min, actualLength: val.length } };
  };
}

@Component({
  selector: 'app-usuario-form-modal',
  imports: [ReactiveFormsModule, LucideDynamicIcon],
  templateUrl: './usuario-form-modal.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class UsuarioFormModal implements OnInit {
  readonly usuario = input<Usuario | null>(null);
  readonly roles = input<RoleCatalogItem[]>([]);
  readonly busy = input<boolean>(false);
  readonly serverError = input<string | null>(null);

  readonly saveSubmitted = output<SaveUsuarioFormValue>();
  readonly cancelled = output<void>();

  protected readonly localError = signal<string | null>(null);
  protected readonly showPassword = signal(false);
  protected readonly selectedRoles = signal<ReadonlySet<string>>(new Set());

  protected readonly form = new FormGroup({
    userName: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.minLength(5)],
    }),
    email: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.email],
    }),
    password: new FormControl('', { nonNullable: true }),
  });

  ngOnInit(): void {
    const current = this.usuario();
    if (current) {
      this.form.patchValue({
        userName: current.userName,
        email: current.email,
        password: '',
      });
      this.form.controls.password.setValidators([optionalMinLength(8)]);

      const currentLower = new Set(current.roles.map((r) => r.toLowerCase()));
      const matched = this.roles()
        .filter((r) => currentLower.has(r.keyName.toLowerCase()))
        .map((r) => r.keyName);
      this.selectedRoles.set(new Set(matched.length ? matched : current.roles));
    } else {
      this.form.controls.password.setValidators([Validators.required, Validators.minLength(8)]);
    }
    this.form.controls.password.updateValueAndValidity({ emitEvent: false });
  }

  protected isRoleSelected(keyName: string): boolean {
    const target = keyName.toLowerCase();
    for (const selected of this.selectedRoles()) {
      if (selected.toLowerCase() === target) return true;
    }
    return false;
  }

  protected toggleRole(keyName: string): void {
    this.selectedRoles.update((current) => {
      const next = new Set(current);
      const existing = [...next].find((r) => r.toLowerCase() === keyName.toLowerCase());
      if (existing) {
        next.delete(existing);
      } else {
        next.add(keyName);
      }
      return next;
    });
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
      userName: raw.userName.trim(),
      email: raw.email.trim(),
      password: raw.password,
      roles: [...this.selectedRoles()],
    });
  }

  private firstValidationMessage(): string {
    const { userName, email, password } = this.form.controls;
    if (userName.hasError('required')) return 'El nombre de usuario es requerido.';
    if (userName.hasError('minlength')) return 'El nombre de usuario debe tener al menos 5 caracteres.';
    if (email.hasError('required')) return 'El correo electrónico es requerido.';
    if (email.hasError('email')) return 'Ingresa un formato de correo electrónico válido.';
    if (password.hasError('required')) return 'La contraseña es requerida.';
    if (password.hasError('minlength')) return 'La contraseña debe tener al menos 8 caracteres.';
    return 'Completa los campos obligatorios.';
  }
}
