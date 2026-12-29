import { DestroyRef, Injectable, Signal, WritableSignal, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Observable, Subject, catchError, debounceTime, finalize, forkJoin, map, of, switchMap, tap } from 'rxjs';
import { toDateOnly } from '../../core/date-format';
import { SystemApiService } from '../../core/system-api.service';

export type Row = Record<string, string | number | boolean>;

export interface ProductSearchHandle {
  readonly searching: Signal<boolean>;
  search(query: string): void;
}

export type StoreKey =
  | 'almacenes'
  | 'categorias'
  | 'productos'
  | 'unidadesMedida'
  | 'operaciones'
  | 'tiposComida'
  | 'tiposMovimiento'
  | 'presupuestos';

const STORE_KEYS: StoreKey[] = [
  'almacenes',
  'categorias',
  'productos',
  'unidadesMedida',
  'operaciones',
  'tiposComida',
  'tiposMovimiento',
  'presupuestos',
];

/** El catálogo puede traer DESAYUNO/ALMUERZO/CENA en `codigo` (semilla) o en `nombre` (códigos numéricos). */
export function matchesMeal(type: Row, meal: string): boolean {
  const target = meal.trim().toUpperCase();
  return [type['codigo'], type['nombre']].some(
    (value) => String(value ?? '').trim().toUpperCase() === target
  );
}

function dateOnly(value: unknown): string {
  if (typeof value !== 'string') return '';
  return /^(\d{4}-\d{2}-\d{2})/.exec(value)?.[1] ?? value;
}

export function apiRecords(response: unknown, label: string): Row[] {
  let value = response;
  const collectionKeys = [
    'items',
    'data',
    'results',
    'result',
    'value',
    'records',
    'rows',
    '$values',
    'payload',
  ];
  for (let depth = 0; depth < 6; depth += 1) {
    if (Array.isArray(value)) {
      return value.map((item) => normalizeRow(item, label));
    }
    if (!value || typeof value !== 'object') break;
    const record = value as Record<string, unknown>;
    const list = Object.entries(record).find(
      ([key, item]) =>
        collectionKeys.includes(key.toLowerCase()) &&
        (Array.isArray(item) || (item !== null && typeof item === 'object'))
    );
    if (!list) {
      const arrays = Object.values(record).filter(Array.isArray);
      if (arrays.length === 1) {
        value = arrays[0];
        continue;
      }
      break;
    }
    value = list[1];
  }
  throw new Error(`La respuesta de "${label}" no contiene una lista reconocible.`);
}

function normalizeRow(value: unknown, label: string): Row {
  if (!value || typeof value !== 'object' || Array.isArray(value)) {
    throw new Error(`La respuesta de "${label}" contiene un registro inválido.`);
  }
  const row = Object.fromEntries(
    Object.entries(value as Record<string, string | number | boolean>).map(([key, item]) => [
      key.toLowerCase() === 'id' ? 'id' : key.length ? `${key[0].toLowerCase()}${key.slice(1)}` : key,
      item,
    ])
  ) as Row;
  for (const key of ['id', 'operacionId', 'tipoComidaId', 'categoriaId', 'unidadMedidaId']) {
    if (typeof row[key] === 'string' && row[key] !== '') {
      const numeric = Number(row[key]);
      if (Number.isFinite(numeric)) row[key] = numeric;
    }
  }
  for (const key of Object.keys(row)) {
    if (typeof row[key] === 'string') row[key] = toDateOnly(row[key] as string);
  }
  for (const key of ['monto', 'precio']) {
    if (typeof row[key] === 'string' && row[key] !== '') {
      const numeric = Number(row[key]);
      if (Number.isFinite(numeric)) row[key] = numeric;
    }
  }
  if (label === 'almacenes' && row['sunat'] === undefined && typeof row['codigoSunat'] === 'string') {
    row['sunat'] = row['codigoSunat'];
  }
  return row;
}

@Injectable({ providedIn: 'root' })
export class MasterDataService {
  private readonly api = inject(SystemApiService);
  private readonly stores = Object.fromEntries(
    STORE_KEYS.map((key) => [key, signal<Row[]>([])])
  ) as Record<StoreKey, WritableSignal<Row[]>>;

  list(store: StoreKey): Signal<Row[]> {
    return this.stores[store].asReadonly();
  }

  load(store: StoreKey): Observable<void> {
    return this.api.listMaster(store).pipe(
      map((response) => apiRecords(response, store)),
      tap((rows) => this.stores[store].set(rows)),
      map(() => undefined)
    );
  }

  /** Busca productos en el backend y los combina con los ya cargados en memoria. */
  searchProducts(term: string, pageSize = 100): Observable<Row[]> {
    const trimmed = term.trim();
    if (!trimmed) {
      return of(this.stores.productos());
    }
    return this.api.listMaster('productos', { page: 1, pageSize, search: trimmed }).pipe(
      map((response) => apiRecords(response, 'productos')),
      tap((rows) => {
        if (rows.length === 0) return;
        this.stores.productos.update((current) => {
          const byId = new Map(current.map((item) => [item['id'], item]));
          for (const row of rows) {
            byId.set(row['id'], row);
          }
          return Array.from(byId.values());
        });
      })
    );
  }

  /** Controlador reactivo con debounce para búsquedas incrementales de productos. */
  createProductSearch(): ProductSearchHandle {
    const searching = signal(false);
    const terms$ = new Subject<string>();
    const destroyRef = inject(DestroyRef);
    let lastSearched = '';

    terms$
      .pipe(
        map((term) => term.trim()),
        tap((trimmed) => searching.set(trimmed.length > 0)),
        debounceTime(250),
        switchMap((trimmed) => {
          if (!trimmed) {
            lastSearched = '';
            searching.set(false);
            return of([]);
          }
          if (trimmed === lastSearched) {
            searching.set(false);
            return of([]);
          }
          lastSearched = trimmed;
          return this.searchProducts(trimmed).pipe(
            catchError(() => of([])),
            finalize(() => searching.set(false))
          );
        }),
        takeUntilDestroyed(destroyRef)
      )
      .subscribe();

    return {
      searching: searching.asReadonly(),
      search: (query: string) => terms$.next(query),
    };
  }

  /** Carga todos los catálogos; un fallo no cancela los demás y se informa al terminar. */
  loadAll(): Observable<void> {
    return forkJoin(
      STORE_KEYS.map((store) =>
        this.load(store).pipe(
          map(() => null),
          catchError((error: unknown) => of(error))
        )
      )
    ).pipe(
      map((results) => {
        const failure = results.find((result) => result !== null);
        if (failure !== undefined) throw failure;
      })
    );
  }

  create(store: StoreKey, value: Row): Observable<void> {
    return this.api.createMaster(store, this.requestBody(store, value)).pipe(map(() => undefined));
  }

  update(store: StoreKey, id: number, value: Row): Observable<void> {
    return this.api
      .updateMaster(store, id, this.requestBody(store, value))
      .pipe(map(() => undefined));
  }

  remove(store: StoreKey, id: number): Observable<void> {
    return this.api.deleteMaster(store, id).pipe(map(() => undefined));
  }

  /** Monto por ración vigente en la fecha (yyyy-MM-dd), o null si no hay presupuesto. */
  presupuestoVigente(operacionId: number | null, tipoComidaCodigo: string, fecha: string): number | null {
    if (operacionId === null || !fecha) {
      return null;
    }
    const tipo = this.stores.tiposComida().find((t) => matchesMeal(t, tipoComidaCodigo));
    if (!tipo) {
      return null;
    }
    const match = this.stores.presupuestos().find((p) => {
      const vigenteDesde = dateOnly(p['vigenteDesde']);
      const vigenteHasta = dateOnly(p['vigenteHasta']);
      return (
        p['operacionId'] === operacionId &&
        p['tipoComidaId'] === tipo['id'] &&
        vigenteDesde <= fecha &&
        (!vigenteHasta || fecha <= vigenteHasta)
      );
    });
    return match ? (match['monto'] as number) : null;
  }

  private requestBody(store: StoreKey, value: Row): Record<string, unknown> {
    const body: Record<string, unknown> = { ...value };
    delete body['id'];
    if (store === 'almacenes') {
      body['codigoSunat'] = body['sunat'];
      delete body['sunat'];
    }
    if (store === 'categorias') body['descripcion'] = body['descripcion'] || null;
    if (store === 'presupuestos') body['vigenteHasta'] = body['vigenteHasta'] || null;
    return body;
  }
}
