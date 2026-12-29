import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { LucideDynamicIcon } from '@lucide/angular';
import { AuthService } from '../../core/auth.service';
import { TENANT_ID } from '../../core/api.config';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, LucideDynamicIcon],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './login.html',
})
export class Login {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  protected readonly tenantId = TENANT_ID;
  protected readonly error = signal<string | null>(null);
  protected readonly showPassword = signal(false);
  protected readonly loading = signal(false);

  protected readonly form = inject(FormBuilder).nonNullable.group({
    username: ['', Validators.required],
    password: ['', Validators.required],
  });

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const { username, password } = this.form.getRawValue();
    this.loading.set(true);
    this.auth.login(username.trim(), password).subscribe({
      next: () => {
        this.error.set(null);
        this.loading.set(false);
        this.router.navigateByUrl(this.auth.defaultRoute());
      },
      error: (err: HttpErrorResponse) => {
        this.loading.set(false);
        this.error.set(
          err.status === 401 || err.status === 400
            ? 'Usuario o contraseña incorrectos'
            : 'No se pudo conectar con el servicio de autenticación',
        );
      },
    });
  }
}
