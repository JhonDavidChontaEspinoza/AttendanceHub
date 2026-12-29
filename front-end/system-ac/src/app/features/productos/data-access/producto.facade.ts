import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, catchError, finalize, forkJoin, of, switchMap, tap } from 'rxjs';
import { apiErrorMessage } from '../../../core/system-api.service';
import { SelectOption } from '../../../shared';
import {
  CategoriaCatalogItem,
  ImportInitialKardexPayload,
  ImportInitialKardexResponse,
  Producto,
  SaveProductoPayload,
  UnidadMedidaCatalogItem,
} from '../models/producto.model';
import { ProductoHttpRepository } from './producto-http.repository';

@Injectable()
export class ProductoFacade {
  private readonly repository = inject(ProductoHttpRepository);

  readonly #productos = signal<Producto[]>([]);
  readonly #total = signal<number>(0);
  readonly #pageIndex = signal<number>(0);
  readonly #pageSize = signal<number>(10);
  readonly #unidadesMedida = signal<UnidadMedidaCatalogItem[]>([]);
  readonly #categorias = signal<CategoriaCatalogItem[]>([]);
  readonly #loading = signal(false);
  readonly #busy = signal(false);
  readonly #pageError = signal<string | null>(null);
  readonly #formError = signal<string | null>(null);
  readonly #canImportKardex = signal(false);

  readonly productos = this.#productos.asReadonly();
  readonly total = this.#total.asReadonly();
  readonly pageIndex = this.#pageIndex.asReadonly();
  readonly pageSize = this.#pageSize.asReadonly();
  readonly unidadesMedida = this.#unidadesMedida.asReadonly();
  readonly categorias = this.#categorias.asReadonly();
  readonly loading = this.#loading.asReadonly();
  readonly busy = this.#busy.asReadonly();
  readonly pageError = this.#pageError.asReadonly();
  readonly formError = this.#formError.asReadonly();
  readonly canImportKardex = this.#canImportKardex.asReadonly();

  readonly unidadMedidaOptions = computed<SelectOption<number>[]>(() =>
    this.#unidadesMedida().map((u) => ({
      value: u.id,
      label: u.codigoComercial || u.codigoSunat || u.nombre,
    }))
  );

  readonly categoriaOptions = computed<SelectOption<number>[]>(() =>
    this.#categorias().map((c) => ({
      value: c.id,
      label: c.nombre,
    }))
  );

  readonly productosEnriquecidos = computed<Producto[]>(() => {
    const uMap = new Map(
      this.#unidadesMedida().map((u) => [u.id, u.codigoComercial || u.codigoSunat || u.nombre])
    );
    const cMap = new Map(this.#categorias().map((c) => [c.id, c.nombre]));

    return this.#productos().map((p) => ({
      ...p,
      unidadMedida: p.unidadMedida || uMap.get(p.unidadMedidaId) || String(p.unidadMedidaId),
      categoria: p.categoria || cMap.get(p.categoriaId) || String(p.categoriaId),
    }));
  });

  clearFormError(): void {
    this.#formError.set(null);
  }

  clearPageError(): void {
    this.#pageError.set(null);
  }

  setPagination(pagination: { pageIndex: number; pageSize: number }): void {
    this.#pageIndex.set(pagination.pageIndex);
    this.#pageSize.set(pagination.pageSize);
    this.loadProductos();
  }

  loadProductos(): void {
    this.#loading.set(true);
    this.#pageError.set(null);
    const page = this.#pageIndex() + 1;
    const pageSize = this.#pageSize();

    this.repository
      .getAll(page, pageSize)
      .pipe(finalize(() => this.#loading.set(false)))
      .subscribe({
        next: (result) => {
          this.applyProductosResult(result);
        },
        error: (err: unknown) => {
          this.#pageError.set(apiErrorMessage(err));
        },
      });
  }

  loadInitialData(): void {
    this.#loading.set(true);
    this.#pageError.set(null);

    this.checkImportAvailability();

    forkJoin({
      productosResult: this.repository.getAll(this.#pageIndex() + 1, this.#pageSize()),
      unidadesMedida: this.repository.getUnidadesMedida(),
      categorias: this.repository.getCategorias(),
    })
      .pipe(finalize(() => this.#loading.set(false)))
      .subscribe({
        next: ({ productosResult, unidadesMedida, categorias }) => {
          this.applyProductosResult(productosResult);
          this.#unidadesMedida.set(unidadesMedida);
          this.#categorias.set(categorias);
        },
        error: (err: unknown) => {
          this.#pageError.set(apiErrorMessage(err));
        },
      });
  }

  private applyProductosResult(result: unknown): void {
    if (Array.isArray(result)) {
      this.#productos.set(result);
      this.#total.set(result.length);
    } else if (result && typeof result === 'object') {
      const paged = result as { items?: Producto[]; total?: number; page?: number; pageSize?: number };
      const items = Array.isArray(paged.items) ? paged.items : [];
      this.#productos.set(items);
      this.#total.set(typeof paged.total === 'number' ? paged.total : items.length);
    } else {
      this.#productos.set([]);
      this.#total.set(0);
    }
  }

  checkImportAvailability(): void {
    this.repository
      .checkImportAvailability()
      .pipe(catchError(() => of({ puedeImportar: false, totalProductos: 0, totalMovimientos: 0 })))
      .subscribe((res) => {
        this.#canImportKardex.set(res.puedeImportar);
      });
  }

  validateDuplicateCode(codigo: string, editingId: number | null): string | null {
    const normalized = codigo.trim().toLowerCase();
    const duplicate = this.#productos().some(
      (p) => p.id !== editingId && p.codigo.trim().toLowerCase() === normalized
    );
    return duplicate ? `Ya existe un registro con código "${codigo.trim()}".` : null;
  }

  save(payload: SaveProductoPayload, editingId: number | null, onSuccess: () => void): void {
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
        switchMap(() => this.repository.getAll(this.#pageIndex() + 1, this.#pageSize())),
        finalize(() => this.#busy.set(false))
      )
      .subscribe({
        next: (result) => {
          this.applyProductosResult(result);
          this.#canImportKardex.set(false);
        },
        error: (err: unknown) => {
          this.#formError.set(apiErrorMessage(err));
        },
      });
  }

  remove(id: number, onSuccess: () => void): void {
    this.#busy.set(true);
    this.#pageError.set(null);

    this.repository
      .delete(id)
      .pipe(
        tap(() => onSuccess()),
        switchMap(() => this.repository.getAll(this.#pageIndex() + 1, this.#pageSize())),
        finalize(() => this.#busy.set(false))
      )
      .subscribe({
        next: (result) => {
          this.applyProductosResult(result);
        },
        error: (err: unknown) => {
          this.#pageError.set(apiErrorMessage(err));
        },
      });
  }

  importInitialKardex(payload: ImportInitialKardexPayload): Observable<ImportInitialKardexResponse> {
    return this.repository.importInitialKardex(payload).pipe(
      tap(() => {
        this.#canImportKardex.set(false);
        this.loadInitialData();
      })
    );
  }
}
