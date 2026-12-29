import { Injectable, inject, signal } from '@angular/core';
import { catchError, finalize, forkJoin, of, switchMap, tap } from 'rxjs';
import { apiErrorMessage } from '../../../core/system-api.service';
import { RoleCatalogItem, SaveUsuarioFormValue, Usuario } from '../models/usuario.model';
import { UsuarioHttpRepository } from './usuario-http.repository';

@Injectable()
export class UsuarioFacade {
  private readonly repository = inject(UsuarioHttpRepository);

  readonly #usuarios = signal<Usuario[]>([]);
  readonly #roles = signal<RoleCatalogItem[]>([]);
  readonly #loading = signal(false);
  readonly #busy = signal(false);
  readonly #pageError = signal<string | null>(null);
  readonly #formError = signal<string | null>(null);

  readonly usuarios = this.#usuarios.asReadonly();
  readonly roles = this.#roles.asReadonly();
  readonly loading = this.#loading.asReadonly();
  readonly busy = this.#busy.asReadonly();
  readonly pageError = this.#pageError.asReadonly();
  readonly formError = this.#formError.asReadonly();

  clearFormError(): void {
    this.#formError.set(null);
  }

  clearPageError(): void {
    this.#pageError.set(null);
  }

  loadInitialData(): void {
    this.#loading.set(true);
    this.#pageError.set(null);

    forkJoin({
      usuarios: this.repository.getAll(),
      roles: this.repository.getRolesByTenant().pipe(catchError(() => of<RoleCatalogItem[]>([]))),
    })
      .pipe(finalize(() => this.#loading.set(false)))
      .subscribe({
        next: ({ usuarios, roles }) => {
          this.#usuarios.set(usuarios);
          this.#roles.set(roles);
        },
        error: (err: unknown) => this.#pageError.set(apiErrorMessage(err)),
      });
  }

  save(formValue: SaveUsuarioFormValue, editingId: string | null, onSuccess: () => void): void {
    this.#busy.set(true);
    this.#formError.set(null);

    const request$ =
      editingId === null
        ? this.repository.create({
            userName: formValue.userName,
            email: formValue.email,
            password: formValue.password,
            roles: formValue.roles,
          })
        : this.repository.update(editingId, {
            userName: formValue.userName,
            email: formValue.email,
            roles: formValue.roles,
            password: formValue.password || null,
          });

    request$
      .pipe(
        tap(() => onSuccess()),
        switchMap(() => this.repository.getAll()),
        finalize(() => this.#busy.set(false))
      )
      .subscribe({
        next: (items) => this.#usuarios.set(items),
        error: (err: unknown) => this.#formError.set(apiErrorMessage(err)),
      });
  }

  remove(id: string, onSuccess: () => void): void {
    this.#busy.set(true);
    this.#pageError.set(null);

    this.repository
      .delete(id)
      .pipe(
        tap(() => onSuccess()),
        switchMap(() => this.repository.getAll()),
        finalize(() => this.#busy.set(false))
      )
      .subscribe({
        next: (items) => this.#usuarios.set(items),
        error: (err: unknown) => this.#pageError.set(apiErrorMessage(err)),
      });
  }
}
