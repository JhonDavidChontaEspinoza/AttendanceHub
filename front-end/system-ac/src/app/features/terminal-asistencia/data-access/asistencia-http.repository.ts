import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import {
  EstadoTerminal,
  MarcacionReciente,
  RegistrarMarcacionPayload,
} from '../models/asistencia.model';

interface RecientesResponse {
  items?: MarcacionReciente[];
}

@Injectable({ providedIn: 'root' })
export class AsistenciaHttpRepository {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${SYSTEM_API_BASE_URL}/asistencia`;

  marcarPorCodigo(payload: RegistrarMarcacionPayload): Observable<MarcacionReciente> {
    return this.http.post<MarcacionReciente>(`${this.baseUrl}/marcar`, payload);
  }

  getRecientes(terminalId?: number | null, limite = 20): Observable<MarcacionReciente[]> {
    let params = new HttpParams().set('limite', limite);
    if (terminalId !== null && terminalId !== undefined) {
      params = params.set('terminalId', terminalId);
    }
    return this.http
      .get<RecientesResponse>(`${this.baseUrl}/marcaciones/recientes`, { params })
      .pipe(map((res) => (Array.isArray(res?.items) ? res.items : [])));
  }

  getEstadoTerminal(terminalId?: number | null): Observable<EstadoTerminal> {
    let params = new HttpParams();
    if (terminalId !== null && terminalId !== undefined) {
      params = params.set('terminalId', terminalId);
    }
    return this.http.get<EstadoTerminal>(`${this.baseUrl}/terminal/estado`, { params });
  }
}
