import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import { Query } from '../../../core/system-api.service';
import { KardexKind } from '../models/movimiento-kardex.model';

@Injectable({ providedIn: 'root' })
export class MovimientoKardexHttpRepository {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = SYSTEM_API_BASE_URL;

  registerEntry(payload: Record<string, unknown>): Observable<unknown> {
    return this.http.post<unknown>(`${this.baseUrl}/movimientos/entradas`, payload);
  }

  registerAdjustment(payload: Record<string, unknown>): Observable<unknown> {
    return this.http.post<unknown>(`${this.baseUrl}/movimientos/ajustes`, payload);
  }

  registerTransfer(payload: Record<string, unknown>): Observable<unknown> {
    return this.http.post<unknown>(`${this.baseUrl}/movimientos/transferencias`, payload);
  }

  getKardex(report: KardexKind, query?: Query): Observable<unknown> {
    return this.http.get<unknown>(`${this.baseUrl}/kardex/${report}`, { params: this.toParams(query) });
  }

  closePeriod(year: number, month: number): Observable<unknown> {
    return this.http.post<unknown>(`${this.baseUrl}/periodos/${year}/${month}/cerrar`, null);
  }

  private toParams(query?: Query): HttpParams | undefined {
    if (!query) return undefined;
    return Object.entries(query).reduce((params, [key, value]) => {
      return value === null || value === undefined ? params : params.set(key, String(value));
    }, new HttpParams());
  }
}
