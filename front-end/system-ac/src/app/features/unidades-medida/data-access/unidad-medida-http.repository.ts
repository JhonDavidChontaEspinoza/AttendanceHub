import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import { SaveUnidadMedidaPayload, UnidadMedida } from '../models/unidad-medida.model';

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

@Injectable({ providedIn: 'root' })
export class UnidadMedidaHttpRepository {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${SYSTEM_API_BASE_URL}/unidades-medida`;

  getAll(page = 1, pageSize = 100): Observable<UnidadMedida[]> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http
      .get<PagedResponse<UnidadMedida> | UnidadMedida[]>(this.baseUrl, { params })
      .pipe(map(unwrapItems));
  }

  create(payload: SaveUnidadMedidaPayload): Observable<UnidadMedida> {
    return this.http.post<UnidadMedida>(this.baseUrl, payload);
  }

  update(id: number, payload: SaveUnidadMedidaPayload): Observable<UnidadMedida> {
    return this.http.put<UnidadMedida>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
