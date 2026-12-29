import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import { Empleado, SaveEmpleadoPayload } from '../models/empleado.model';

interface PagedResponse<T> {
  items?: T[];
}

@Injectable({ providedIn: 'root' })
export class EmpleadoHttpRepository {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${SYSTEM_API_BASE_URL}/empleados`;

  getAll(page = 1, pageSize = 100, search = ''): Observable<Empleado[]> {
    let params = new HttpParams().set('page', page).set('pageSize', pageSize);
    if (search.trim()) {
      params = params.set('search', search.trim());
    }
    return this.http
      .get<PagedResponse<Empleado> | Empleado[]>(this.baseUrl, { params })
      .pipe(map((res) => (Array.isArray(res) ? res : (res?.items ?? []))));
  }

  create(payload: SaveEmpleadoPayload): Observable<Empleado> {
    return this.http.post<Empleado>(this.baseUrl, payload);
  }

  update(id: number, payload: SaveEmpleadoPayload): Observable<Empleado> {
    return this.http.put<Empleado>(`${this.baseUrl}/${id}`, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
