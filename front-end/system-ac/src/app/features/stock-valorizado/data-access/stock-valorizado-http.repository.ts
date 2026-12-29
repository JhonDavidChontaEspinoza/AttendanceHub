import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import {
  StockValorizadoFilter,
  StockValorizadoResponse,
} from '../models/stock-valorizado.model';

@Injectable({ providedIn: 'root' })
export class StockValorizadoHttpRepository {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = SYSTEM_API_BASE_URL;

  getStockValorizado(filter: StockValorizadoFilter): Observable<StockValorizadoResponse> {
    let params = new HttpParams();
    if (filter.almacenId !== undefined && filter.almacenId !== null) {
      params = params.set('almacenId', filter.almacenId.toString());
    }
    if (filter.search?.trim()) {
      params = params.set('search', filter.search.trim());
    }

    return this.http.get<StockValorizadoResponse>(`${this.baseUrl}/kardex/stock-valorizado`, { params });
  }
}
