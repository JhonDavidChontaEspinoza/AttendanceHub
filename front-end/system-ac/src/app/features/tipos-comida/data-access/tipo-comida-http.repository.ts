import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import { TipoComida } from '../models/tipo-comida.model';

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
export class TipoComidaHttpRepository {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${SYSTEM_API_BASE_URL}/tipos-comida`;

  getAll(): Observable<TipoComida[]> {
    return this.http
      .get<ItemsResponse<TipoComida> | TipoComida[]>(this.baseUrl)
      .pipe(map(unwrapItems));
  }
}
