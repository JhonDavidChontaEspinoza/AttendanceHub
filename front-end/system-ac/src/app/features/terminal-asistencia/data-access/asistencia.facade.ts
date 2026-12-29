import { Injectable, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { apiErrorMessage } from '../../../core/system-api.service';
import {
  EstadoTerminal,
  MarcacionReciente,
  MetodoIdentificacion,
  TIPO_MARCACION,
  TipoMarcacion,
} from '../models/asistencia.model';
import { AsistenciaHttpRepository } from './asistencia-http.repository';

@Injectable()
export class AsistenciaFacade {
  private readonly repository = inject(AsistenciaHttpRepository);

  readonly #estadoTerminal = signal<EstadoTerminal | null>(null);
  readonly #recientes = signal<MarcacionReciente[]>([]);
  readonly #loading = signal(false);
  readonly #submitting = signal(false);
  readonly #selectedTipo = signal<TipoMarcacion>(TIPO_MARCACION.ENTRADA);
  readonly #lastSuccess = signal<MarcacionReciente | null>(null);
  readonly #errorMessage = signal<string | null>(null);
  readonly #online = signal<boolean>(typeof navigator !== 'undefined' ? navigator.onLine : true);

  readonly estadoTerminal = this.#estadoTerminal.asReadonly();
  readonly recientes = this.#recientes.asReadonly();
  readonly loading = this.#loading.asReadonly();
  readonly submitting = this.#submitting.asReadonly();
  readonly selectedTipo = this.#selectedTipo.asReadonly();
  readonly lastSuccess = this.#lastSuccess.asReadonly();
  readonly errorMessage = this.#errorMessage.asReadonly();
  readonly online = this.#online.asReadonly();

  init(): void {
    this.#loading.set(true);
    this.repository.getEstadoTerminal().subscribe({
      next: (estado) => {
        this.#estadoTerminal.set(estado);
        this.#online.set(estado.enLinea);
        this.loadRecientes(estado.terminalId);
      },
      error: () => {
        this.#online.set(false);
        this.loadRecientes(null);
      },
    });
  }

  loadRecientes(terminalId: number | null): void {
    this.repository
      .getRecientes(terminalId, 20)
      .pipe(finalize(() => this.#loading.set(false)))
      .subscribe({
        next: (items) => {
          this.#recientes.set(items);
          this.#online.set(true);
        },
        error: (err: unknown) => {
          this.#errorMessage.set(apiErrorMessage(err));
        },
      });
  }

  selectTipo(tipo: TipoMarcacion): void {
    this.#selectedTipo.set(tipo);
    this.#errorMessage.set(null);
  }

  setOnline(isOnline: boolean): void {
    this.#online.set(isOnline);
  }

  marcar(
    codigo: string,
    metodo: MetodoIdentificacion | null,
    notas: string,
    onCompleted?: (success: boolean) => void
  ): void {
    const clean = codigo.trim();
    if (!clean) {
      this.#errorMessage.set('Ingresa o escanea un DNI (8 dígitos) o código RFID (10 dígitos).');
      return;
    }

    if (this.#submitting()) {
      return;
    }

    this.#submitting.set(true);
    this.#errorMessage.set(null);

    this.repository
      .marcarPorCodigo({
        codigo: clean,
        tipoMarcacion: this.#selectedTipo(),
        metodoIdentificacion: metodo,
        notas: notas.trim() || null,
        terminalId: this.#estadoTerminal()?.terminalId ?? null,
      })
      .pipe(finalize(() => this.#submitting.set(false)))
      .subscribe({
        next: (marcacion) => {
          this.#online.set(true);
          this.#lastSuccess.set(marcacion);
          this.#recientes.update((items) => [marcacion, ...items].slice(0, 30));
          onCompleted?.(true);
        },
        error: (err: unknown) => {
          this.#lastSuccess.set(null);
          this.#errorMessage.set(apiErrorMessage(err));
          onCompleted?.(false);
        },
      });
  }

  clearSessionHistory(): void {
    this.#recientes.set([]);
  }

  clearFeedback(): void {
    this.#errorMessage.set(null);
    this.#lastSuccess.set(null);
  }
}
