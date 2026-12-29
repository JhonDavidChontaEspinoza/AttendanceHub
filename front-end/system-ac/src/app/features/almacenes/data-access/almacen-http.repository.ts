import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import { Almacen, SaveAlmacenPayload } from '../models/almacen.model';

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
export class AlmacenHttpRepository {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${SYSTEM_API_BASE_URL}/almacenes`;

  getAll(page = 1, pageSize = 100): Observable<Almacen[]> {
    const params = new HttpParams().set('page', page).set('pageSize', pageSize);
    return this.http
      .get<PagedResponse<Almacen> | Almacen[]>(this.baseUrl, { params })
      .pipe(map(unwrapItems));
  }

  create(payload: SaveAlmacenPayload): Observable<Almacen> {
    return this.http.post<Almacen>(this.baseUrl, payload);
  }

  update(id: number, payload: SaveAlmacenPayload): Observable<Almacen> {
    return this.http.put<Almacen>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
