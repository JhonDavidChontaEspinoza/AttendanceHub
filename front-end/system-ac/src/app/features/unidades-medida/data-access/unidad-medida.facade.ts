import { Injectable, inject, signal } from '@angular/core';
import { finalize, switchMap, tap } from 'rxjs';
import { apiErrorMessage } from '../../../core/system-api.service';
import { SaveUnidadMedidaPayload, UnidadMedida } from '../models/unidad-medida.model';
import { UnidadMedidaHttpRepository } from './unidad-medida-http.repository';

@Injectable()
export class UnidadMedidaFacade {
  private readonly repository = inject(UnidadMedidaHttpRepository);

  readonly #unidades = signal<UnidadMedida[]>([]);
  readonly #loading = signal(false);
  readonly #busy = signal(false);
  readonly #pageError = signal<string | null>(null);
  readonly #formError = signal<string | null>(null);

  readonly unidades = this.#unidades.asReadonly();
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
        next: (items) => this.#unidades.set(items),
        error: (err: unknown) => this.#pageError.set(apiErrorMessage(err)),
      });
  }

  validateDuplicateSunat(codigoSunat: string, editingId: number | null): string | null {
    const normalized = codigoSunat.trim().toLowerCase();
    const duplicate = this.#unidades().some(
      (u) => u.id !== editingId && u.codigoSunat.trim().toLowerCase() === normalized
    );
    return duplicate
      ? `Ya existe un registro con código SUNAT "${codigoSunat.trim()}".`
      : null;
  }

  save(payload: SaveUnidadMedidaPayload, editingId: number | null, onSuccess: () => void): void {
    const validationError = this.validateDuplicateSunat(payload.codigoSunat, editingId);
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
        next: (items) => this.#unidades.set(items),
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
        next: (items) => this.#unidades.set(items),
        error: (err: unknown) => this.#pageError.set(apiErrorMessage(err)),
      });
  }
}
