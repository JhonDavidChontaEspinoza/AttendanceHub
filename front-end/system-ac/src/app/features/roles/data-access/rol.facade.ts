import { Injectable, inject, signal } from '@angular/core';
import { Observable, finalize, switchMap, tap } from 'rxjs';
import { apiErrorMessage } from '../../../core/system-api.service';
import { Rol, SaveRolFormValue } from '../models/rol.model';
import { RolHttpRepository } from './rol-http.repository';

@Injectable()
export class RolFacade {
  private readonly repository = inject(RolHttpRepository);

  readonly #roles = signal<Rol[]>([]);
  readonly #loading = signal(false);
  readonly #busy = signal(false);
  readonly #pageError = signal<string | null>(null);
  readonly #formError = signal<string | null>(null);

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

  loadAll(): void {
    this.#loading.set(true);
    this.#pageError.set(null);

    this.repository
      .getAllByTenant()
      .pipe(finalize(() => this.#loading.set(false)))
      .subscribe({
        next: (items) => this.#roles.set(items),
        error: (err: unknown) => this.#pageError.set(apiErrorMessage(err)),
      });
  }

  save(formValue: SaveRolFormValue, editingId: string | null, onSuccess: () => void): void {
    this.#busy.set(true);
    this.#formError.set(null);

    const translations: Record<string, string> = {};
    if (formValue.esName.trim()) translations['es'] = formValue.esName.trim();
    if (formValue.enName.trim()) translations['en'] = formValue.enName.trim();

    const request$: Observable<unknown> =
      editingId === null
        ? this.repository.create({
            keyName: formValue.keyName.trim(),
            translations,
          })
        : this.repository.update(editingId, {
            newKeyName: formValue.keyName.trim(),
            translations,
          });

    request$
      .pipe(
        tap(() => onSuccess()),
        switchMap(() => this.repository.getAllByTenant()),
        finalize(() => this.#busy.set(false))
      )
      .subscribe({
        next: (items) => this.#roles.set(items),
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
        switchMap(() => this.repository.getAllByTenant()),
        finalize(() => this.#busy.set(false))
      )
      .subscribe({
        next: (items) => this.#roles.set(items),
        error: (err: unknown) => this.#pageError.set(apiErrorMessage(err)),
      });
  }
}
