import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import { toDateOnly } from '../../../core/date-format';
import {
  OperacionCatalogItem,
  PresupuestoRacion,
  SavePresupuestoRacionPayload,
  TipoComidaCatalogItem,
} from '../models/presupuesto-racion.model';

interface PagedResponse<T> {
  page?: number;
  pageSize?: number;
  total?: number;
  items?: T[];
}

function unwrapItems<T>(response: PagedResponse<T> | T[]): T[] {
  if (Array.isArray(response)) {
    return response;
  }
  return Array.isArray(response?.items) ? response.items : [];
}

function normalizePresupuesto(item: PresupuestoRacion): PresupuestoRacion {
  return {
    ...item,
    vigenteDesde: toDateOnly(item.vigenteDesde),
    vigenteHasta: item.vigenteHasta ? toDateOnly(item.vigenteHasta) : null,
  };
}

@Injectable({ providedIn: 'root' })
export class PresupuestoRacionHttpRepository {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = SYSTEM_API_BASE_URL;

  getAll(page = 1, pageSize = 100): Observable<PresupuestoRacion[]> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http
      .get<PagedResponse<PresupuestoRacion> | PresupuestoRacion[]>(
        `${this.baseUrl}/presupuestos-racion`,
        { params }
      )
      .pipe(
        map(unwrapItems),
        map((items) => items.map(normalizePresupuesto))
      );
  }

  create(payload: SavePresupuestoRacionPayload): Observable<PresupuestoRacion> {
    return this.http.post<PresupuestoRacion>(`${this.baseUrl}/presupuestos-racion`, payload);
  }

  update(id: number, payload: SavePresupuestoRacionPayload): Observable<PresupuestoRacion> {
    return this.http.put<PresupuestoRacion>(`${this.baseUrl}/presupuestos-racion/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/presupuestos-racion/${id}`);
  }

  getOperaciones(page = 1, pageSize = 100): Observable<OperacionCatalogItem[]> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http
      .get<PagedResponse<OperacionCatalogItem> | OperacionCatalogItem[]>(
        `${this.baseUrl}/operaciones`,
        { params }
      )
      .pipe(map(unwrapItems));
  }

  getTiposComida(): Observable<TipoComidaCatalogItem[]> {
    return this.http
      .get<PagedResponse<TipoComidaCatalogItem> | TipoComidaCatalogItem[]>(
        `${this.baseUrl}/tipos-comida`
      )
      .pipe(map(unwrapItems));
  }
}
