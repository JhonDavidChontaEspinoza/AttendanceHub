import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import { TipoMovimiento } from '../models/tipo-movimiento.model';

interface ItemsResponse<T> {
  items?: T[];
}

function unwrapItems<T>(response: ItemsResponse<T> | T[]): T[] {
  if (Array.isArray(response)) {
    return response;
  }
  return Array.isArray(response?.items) ? response.items : [];
}

@Injectable({ providedIn: 'root' })
export class TipoMovimientoHttpRepository {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${SYSTEM_API_BASE_URL}/tipos-movimiento`;

  getAll(): Observable<TipoMovimiento[]> {
    return this.http
      .get<ItemsResponse<TipoMovimiento> | TipoMovimiento[]>(this.baseUrl)
      .pipe(map(unwrapItems));
  }
}
