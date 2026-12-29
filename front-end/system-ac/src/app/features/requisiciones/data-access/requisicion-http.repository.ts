import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import { Query } from '../../../core/system-api.service';
import { RequisitionStatusAction } from '../models/requisicion.model';

@Injectable({ providedIn: 'root' })
export class RequisicionHttpRepository {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${SYSTEM_API_BASE_URL}/requisiciones`;

  list(query: Query = {}): Observable<unknown> {
    return this.http.get<unknown>(this.baseUrl, { params: this.toParams(query) });
  }

  getById(id: number): Observable<unknown> {
    return this.http.get<unknown>(`${this.baseUrl}/${id}`);
  }

  create(payload: Record<string, unknown>): Observable<unknown> {
    return this.http.post<unknown>(this.baseUrl, payload);
  }

  update(id: number, payload: Record<string, unknown>): Observable<unknown> {
    return this.http.put<unknown>(`${this.baseUrl}/${id}`, payload);
  }

  changeStatus(id: number, action: RequisitionStatusAction): Observable<unknown> {
    return this.http.post<unknown>(`${this.baseUrl}/${id}/${action}`, null);
  }

  private toParams(query?: Query): HttpParams | undefined {
    if (!query) return undefined;
    return Object.entries(query).reduce((params, [key, value]) => {
      return value === null || value === undefined ? params : params.set(key, String(value));
    }, new HttpParams());
  }
}
