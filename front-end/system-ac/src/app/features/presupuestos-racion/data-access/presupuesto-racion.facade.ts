import { Injectable, computed, inject, signal } from '@angular/core';
import { finalize, forkJoin, switchMap, tap } from 'rxjs';
import { apiErrorMessage } from '../../../core/system-api.service';
import { SelectOption } from '../../../shared';
import {
  OperacionCatalogItem,
  PresupuestoRacion,
  SavePresupuestoRacionPayload,
  TipoComidaCatalogItem,
} from '../models/presupuesto-racion.model';
import { PresupuestoRacionHttpRepository } from './presupuesto-racion-http.repository';

function rangesOverlap(aFrom: string, aTo: string | null, bFrom: string, bTo: string | null): boolean {
  return aFrom <= (bTo || '9999-12-31') && bFrom <= (aTo || '9999-12-31');
}

@Injectable()
export class PresupuestoRacionFacade {
  private readonly repository = inject(PresupuestoRacionHttpRepository);

  readonly #presupuestos = signal<PresupuestoRacion[]>([]);
  readonly #operaciones = signal<OperacionCatalogItem[]>([]);
  readonly #tiposComida = signal<TipoComidaCatalogItem[]>([]);
  readonly #loading = signal(false);
  readonly #busy = signal(false);
  readonly #pageError = signal<string | null>(null);
  readonly #formError = signal<string | null>(null);

  readonly presupuestos = this.#presupuestos.asReadonly();
  readonly operaciones = this.#operaciones.asReadonly();
  readonly tiposComida = this.#tiposComida.asReadonly();
  readonly loading = this.#loading.asReadonly();
  readonly busy = this.#busy.asReadonly();
  readonly pageError = this.#pageError.asReadonly();
  readonly formError = this.#formError.asReadonly();

  readonly operacionOptions = computed<SelectOption<number>[]>(() =>
    this.#operaciones().map((o) => ({
      value: o.id,
      label: `${o.codigo} - ${o.nombre}`,
    }))
  );

  readonly tipoComidaOptions = computed<SelectOption<number>[]>(() =>
    this.#tiposComida().map((t) => ({
      value: t.id,
      label: t.nombre,
    }))
  );

  readonly presupuestosEnriquecidos = computed<PresupuestoRacion[]>(() => {
    const oMap = new Map(this.#operaciones().map((o) => [o.id, `${o.codigo} - ${o.nombre}`]));
    const tMap = new Map(this.#tiposComida().map((t) => [t.id, t.nombre]));

    return this.#presupuestos().map((p) => ({
      ...p,
      operacion: oMap.get(p.operacionId) || p.operacion || String(p.operacionId),
      tipoComida: tMap.get(p.tipoComidaId) || p.tipoComida || String(p.tipoComidaId),
    }));
  });

  clearFormError(): void {
    this.#formError.set(null);
  }

  loadInitialData(): void {
    this.#loading.set(true);
    this.#pageError.set(null);

    forkJoin({
      presupuestos: this.repository.getAll(),
      operaciones: this.repository.getOperaciones(),
      tiposComida: this.repository.getTiposComida(),
    })
      .pipe(finalize(() => this.#loading.set(false)))
      .subscribe({
        next: ({ presupuestos, operaciones, tiposComida }) => {
          this.#presupuestos.set(presupuestos);
          this.#operaciones.set(operaciones);
          this.#tiposComida.set(tiposComida);
        },
        error: (err: unknown) => {
          this.#pageError.set(apiErrorMessage(err));
        },
      });
  }

  validateRules(payload: SavePresupuestoRacionPayload, editingId: number | null): string | null {
    if (!(payload.monto > 0)) {
      return 'El monto debe ser mayor a 0.';
    }
    if (payload.vigenteHasta && payload.vigenteHasta < payload.vigenteDesde) {
      return 'La vigencia hasta no puede ser menor a la vigencia desde.';
    }
    const overlaps = this.#presupuestos()
      .filter((p) => p.id !== editingId)
      .some(
        (p) =>
          p.operacionId === payload.operacionId &&
          p.tipoComidaId === payload.tipoComidaId &&
          rangesOverlap(payload.vigenteDesde, payload.vigenteHasta, p.vigenteDesde, p.vigenteHasta)
      );
    return overlaps
      ? 'Ya existe un presupuesto para esa operación y comida que se solapa con esa vigencia.'
      : null;
  }

  save(payload: SavePresupuestoRacionPayload, editingId: number | null, onSuccess: () => void): void {
    const validationError = this.validateRules(payload, editingId);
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
        next: (items) => this.#presupuestos.set(items),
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
        next: (items) => this.#presupuestos.set(items),
        error: (err: unknown) => this.#pageError.set(apiErrorMessage(err)),
      });
  }
}
