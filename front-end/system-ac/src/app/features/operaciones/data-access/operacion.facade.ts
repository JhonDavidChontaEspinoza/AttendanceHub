import { Injectable, inject, signal } from '@angular/core';
import { finalize, switchMap, tap } from 'rxjs';
import { apiErrorMessage } from '../../../core/system-api.service';
import { Operacion, SaveOperacionPayload } from '../models/operacion.model';
import { OperacionHttpRepository } from './operacion-http.repository';

@Injectable()
export class OperacionFacade {
  private readonly repository = inject(OperacionHttpRepository);

  readonly #operaciones = signal<Operacion[]>([]);
  readonly #loading = signal(false);
  readonly #busy = signal(false);
  readonly #pageError = signal<string | null>(null);
  readonly #formError = signal<string | null>(null);

  readonly operaciones = this.#operaciones.asReadonly();
  readonly loading = this.#loading.asReadonly();
  readonly busy = this.#busy.asReadonly();
  readonly pageError = this.#pageError.asReadonly();
  readonly formError = this.#formError.asReadonly();

  clearFormError(): void {
    this.#formError.set(null);
  }

  loadAll(): void {
    this.#loading.set(true);
    this.#pageError.set(null);

    this.repository
      .getAll()
      .pipe(finalize(() => this.#loading.set(false)))
      .subscribe({
        next: (items) => this.#operaciones.set(items),
        error: (err: unknown) => this.#pageError.set(apiErrorMessage(err)),
      });
  }

  validateDuplicateCode(codigo: string, editingId: number | null): string | null {
    const normalized = codigo.trim().toLowerCase();
    const duplicate = this.#operaciones().some(
      (o) => o.id !== editingId && o.codigo.trim().toLowerCase() === normalized
    );
    return duplicate ? `Ya existe un registro con código "${codigo.trim()}".` : null;
  }

  save(payload: SaveOperacionPayload, editingId: number | null, onSuccess: () => void): void {
    const validationError = this.validateDuplicateCode(payload.codigo, editingId);
    if (validationError) {
      this.#formError.set(validationError);
      return;
    }

    this.#busy.set(true);
    this.#formError.set(null);

    const request$ =
      editingId === null
        ? this.repository.create(payload)
        : this.repository.update(editingId, payload);

    request$
      .pipe(
        tap(() => onSuccess()),
        switchMap(() => this.repository.getAll()),
        finalize(() => this.#busy.set(false))
      )
      .subscribe({
        next: (items) => this.#operaciones.set(items),
        error: (err: unknown) => this.#formError.set(apiErrorMessage(err)),
      });
  }

  remove(id: number, onSuccess: () => void): void {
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
        next: (items) => this.#operaciones.set(items),
        error: (err: unknown) => this.#pageError.set(apiErrorMessage(err)),
      });
  }
}
