import { Injectable, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { apiErrorMessage } from '../../../core/system-api.service';
import { TipoComida } from '../models/tipo-comida.model';
import { TipoComidaHttpRepository } from './tipo-comida-http.repository';

@Injectable()
export class TipoComidaFacade {
  private readonly repository = inject(TipoComidaHttpRepository);

  readonly #tiposComida = signal<TipoComida[]>([]);
  readonly #loading = signal(false);
  readonly #pageError = signal<string | null>(null);

  readonly tiposComida = this.#tiposComida.asReadonly();
  readonly loading = this.#loading.asReadonly();
  readonly pageError = this.#pageError.asReadonly();

  loadAll(): void {
    this.#loading.set(true);
    this.#pageError.set(null);

    this.repository
      .getAll()
      .pipe(finalize(() => this.#loading.set(false)))
      .subscribe({
        next: (items) => this.#tiposComida.set(items),
        error: (err: unknown) => this.#pageError.set(apiErrorMessage(err)),
      });
  }
}
