import { Injectable, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { apiErrorMessage } from '../../../core/system-api.service';
import { TipoMovimiento } from '../models/tipo-movimiento.model';
import { TipoMovimientoHttpRepository } from './tipo-movimiento-http.repository';

@Injectable()
export class TipoMovimientoFacade {
  private readonly repository = inject(TipoMovimientoHttpRepository);

  readonly #tiposMovimiento = signal<TipoMovimiento[]>([]);
  readonly #loading = signal(false);
  readonly #pageError = signal<string | null>(null);

  readonly tiposMovimiento = this.#tiposMovimiento.asReadonly();
  readonly loading = this.#loading.asReadonly();
  readonly pageError = this.#pageError.asReadonly();

  loadAll(): void {
    this.#loading.set(true);
    this.#pageError.set(null);

    this.repository
      .getAll()
      .pipe(finalize(() => this.#loading.set(false)))
      .subscribe({
        next: (items) => this.#tiposMovimiento.set(items),
        error: (err: unknown) => this.#pageError.set(apiErrorMessage(err)),
      });
  }
}
