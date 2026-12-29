import { Injectable, inject, signal } from '@angular/core';
import { finalize, switchMap, tap } from 'rxjs';
import { apiErrorMessage } from '../../../core/system-api.service';
import { Empleado, SaveEmpleadoPayload } from '../models/empleado.model';
import { EmpleadoHttpRepository } from './empleado-http.repository';

@Injectable()
export class EmpleadoFacade {
  private readonly repository = inject(EmpleadoHttpRepository);

  readonly #empleados = signal<Empleado[]>([]);
  readonly #loading = signal(false);
  readonly #busy = signal(false);
  readonly #pageError = signal<string | null>(null);
  readonly #formError = signal<string | null>(null);

  readonly empleados = this.#empleados.asReadonly();
  readonly loading = this.#loading.asReadonly();
  readonly busy = this.#busy.asReadonly();
  readonly pageError = this.#pageError.asReadonly();
  readonly formError = this.#formError.asReadonly();

  clearFormError(): void {
    this.#formError.set(null);
  }

  loadAll(search = ''): void {
    this.#loading.set(true);
    this.#pageError.set(null);

    this.repository
      .getAll(1, 100, search)
      .pipe(finalize(() => this.#loading.set(false)))
      .subscribe({
        next: (items) => this.#empleados.set(items),
        error: (err: unknown) => this.#pageError.set(apiErrorMessage(err)),
      });
  }

  save(payload: SaveEmpleadoPayload, editingId: number | null, onSuccess: () => void): void {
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
        next: (items) => this.#empleados.set(items),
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
        next: (items) => this.#empleados.set(items),
        error: (err: unknown) => this.#pageError.set(apiErrorMessage(err)),
      });
  }
}
