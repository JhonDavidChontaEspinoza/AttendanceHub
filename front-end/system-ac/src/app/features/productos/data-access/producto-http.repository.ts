import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import {
  CategoriaCatalogItem,
  ImportInitialKardexPayload,
  ImportInitialKardexResponse,
  KardexImportDisponibilidad,
  Producto,
  SaveProductoPayload,
  UnidadMedidaCatalogItem,
} from '../models/producto.model';

export interface PagedResponse<T> {
  page?: number;
  pageSize?: number;
  total?: number;
  items?: T[];
}

export interface PagedResult<T> {
  page: number;
  pageSize: number;
  total: number;
  items: T[];
}

function unwrapItems<T>(response: PagedResponse<T> | T[]): T[] {
  if (Array.isArray(response)) {
    return response;
  }
  return Array.isArray(response?.items) ? response.items : [];
}

@Injectable({ providedIn: 'root' })
export class ProductoHttpRepository {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = SYSTEM_API_BASE_URL;

  getAll(page = 1, pageSize = 10): Observable<PagedResult<Producto>> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http
      .get<PagedResponse<Producto> | Producto[]>(`${this.baseUrl}/productos`, { params })
      .pipe(
        map((response) => {
          if (Array.isArray(response)) {
            return { page, pageSize, total: response.length, items: response };
          }
          const items = Array.isArray(response?.items) ? response.items : [];
          const total = typeof response?.total === 'number' ? response.total : items.length;
          return {
            page: response?.page ?? page,
            pageSize: response?.pageSize ?? pageSize,
            total,
            items,
          };
        })
      );
  }

  create(payload: SaveProductoPayload): Observable<Producto> {
    return this.http.post<Producto>(`${this.baseUrl}/productos`, payload);
  }

  update(id: number, payload: SaveProductoPayload): Observable<Producto> {
    return this.http.put<Producto>(`${this.baseUrl}/productos/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/productos/${id}`);
  }

  getUnidadesMedida(page = 1, pageSize = 100): Observable<UnidadMedidaCatalogItem[]> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http
      .get<PagedResponse<UnidadMedidaCatalogItem> | UnidadMedidaCatalogItem[]>(
        `${this.baseUrl}/unidades-medida`,
        { params }
      )
      .pipe(map(unwrapItems));
  }

  getCategorias(page = 1, pageSize = 100): Observable<CategoriaCatalogItem[]> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http
      .get<PagedResponse<CategoriaCatalogItem> | CategoriaCatalogItem[]>(
        `${this.baseUrl}/categorias`,
        { params }
      )
      .pipe(map(unwrapItems));
  }

  checkImportAvailability(): Observable<KardexImportDisponibilidad> {
    return this.http.get<KardexImportDisponibilidad>(
      `${this.baseUrl}/productos/importar-kardex/disponibilidad`
    );
  }

  importInitialKardex(payload: ImportInitialKardexPayload): Observable<ImportInitialKardexResponse> {
    return this.http.post<ImportInitialKardexResponse>(
      `${this.baseUrl}/productos/importar-kardex`,
      payload
    );
  }
}
