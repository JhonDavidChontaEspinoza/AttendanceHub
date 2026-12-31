import { HttpClient, HttpErrorResponse, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { SYSTEM_API_BASE_URL } from './api.config';

export type MasterEndpoint =
  | 'unidades-medida'
  | 'operaciones'
  | 'tipos-comida'
  | 'tipos-movimiento'
  | 'presupuestos-racion'
  | 'almacenes'
  | 'categorias'
  | 'productos';

export interface DniConsultaResult {
  dni: string;
  nombres: string;
  apellidoPaterno: string;
  apellidoMaterno: string;
  nombreCompleto: string;
  codVerifica?: string | null;
}

export interface RucConsultaResult {
  ruc: string;
  razonSocial: string;
  nombreComercial?: string | null;
  estado?: string | null;
  condicion?: string | null;
  direccion?: string | null;
  departamento?: string | null;
  provincia?: string | null;
  distrito?: string | null;
  ubigeo?: string | null;
}

export type Query = Record<string, string | number | null | undefined>;

function extractMessageFromBody(body: unknown): string | null {
  if (typeof body === 'string') {
    const trimmed = body.trim();
    if (!trimmed) return null;
    if (trimmed.startsWith('{')) {
      try {
        return extractMessageFromBody(JSON.parse(trimmed));
      } catch {
        return trimmed;
      }
    }
    return trimmed;
  }
  if (body && typeof body === 'object') {
    const record = body as Record<string, unknown>;
    const message = record['message'];
    if (typeof message === 'string' && message.trim()) return message;
    const detail = record['detail'];
    if (typeof detail === 'string' && detail.trim()) return detail;
    const errors = record['errors'];
    if (errors && typeof errors === 'object') {
      const flat = Object.values(errors as Record<string, unknown>)
        .flatMap((v) => (Array.isArray(v) ? v : [v]))
        .filter((v): v is string => typeof v === 'string' && v.trim().length > 0);
      if (flat.length > 0) return flat.join(' ');
    }
    const title = record['title'];
    if (typeof title === 'string' && title.trim()) return title;
  }
  return null;
}

export function apiErrorMessage(error: unknown): string {
  if (error instanceof HttpErrorResponse) {
    return (
      extractMessageFromBody(error.error) ??
      (error.message || 'No se pudo completar la solicitud al servidor.')
    );
  }
  return error instanceof Error ? error.message : 'No se pudo completar la solicitud al servidor.';
}

const MASTER_ENDPOINTS: Record<string, MasterEndpoint> = {
  unidadesMedida: 'unidades-medida',
  operaciones: 'operaciones',
  tiposComida: 'tipos-comida',
  tiposMovimiento: 'tipos-movimiento',
  presupuestos: 'presupuestos-racion',
  almacenes: 'almacenes',
  categorias: 'categorias',
  productos: 'productos',
};

@Injectable({ providedIn: 'root' })
export class SystemApiService {
  private readonly http = inject(HttpClient);
  private readonly base = SYSTEM_API_BASE_URL;

  masterEndpoint(store: string): MasterEndpoint {
    const endpoint = MASTER_ENDPOINTS[store];
    if (!endpoint) {
      throw new Error(`No existe un endpoint configurado para "${store}".`);
    }
    return endpoint;
  }

  listMaster(store: string, query?: Query): Observable<unknown> {
    const endpoint = this.masterEndpoint(store);
    const params = ['tipos-comida', 'tipos-movimiento'].includes(endpoint)
      ? query
      : { page: 1, pageSize: 100, ...query };
    return this.http.get<unknown>(`${this.base}/${endpoint}`, { params: this.params(params) });
  }

  createMaster(store: string, value: Record<string, unknown>): Observable<unknown> {
    return this.http.post<unknown>(`${this.base}/${this.masterEndpoint(store)}`, value);
  }

  updateMaster(store: string, id: number, value: Record<string, unknown>): Observable<unknown> {
    return this.http.put<unknown>(`${this.base}/${this.masterEndpoint(store)}/${id}`, value);
  }

  deleteMaster(store: string, id: number): Observable<unknown> {
    return this.http.delete<unknown>(`${this.base}/${this.masterEndpoint(store)}/${id}`);
  }

  registerEntry(value: unknown): Observable<unknown> {
    return this.http.post<unknown>(`${this.base}/movimientos/entradas`, value);
  }

  registerAdjustment(value: unknown): Observable<unknown> {
    return this.http.post<unknown>(`${this.base}/movimientos/ajustes`, value);
  }

  registerTransfer(value: unknown): Observable<unknown> {
    return this.http.post<unknown>(`${this.base}/movimientos/transferencias`, value);
  }

  getKardex(report: 'fisico' | 'valorizado', filters: Query): Observable<unknown> {
    return this.http.get<unknown>(`${this.base}/kardex/${report}`, { params: this.params(filters) });
  }

  closePeriod(year: number, month: number): Observable<unknown> {
    return this.http.post<unknown>(`${this.base}/periodos/${year}/${month}/cerrar`, null);
  }

  listRequisitions(query: Query = {}): Observable<unknown> {
    return this.http.get<unknown>(`${this.base}/requisiciones`, { params: this.params(query) });
  }

  getRequisition(id: number): Observable<unknown> {
    return this.http.get<unknown>(`${this.base}/requisiciones/${id}`);
  }

  createRequisition(value: unknown): Observable<unknown> {
    return this.http.post<unknown>(`${this.base}/requisiciones`, value);
  }

  updateRequisition(id: number, value: unknown): Observable<unknown> {
    return this.http.put<unknown>(`${this.base}/requisiciones/${id}`, value);
  }

  changeRequisitionStatus(id: number, action: 'aprobar' | 'despachar' | 'anular'): Observable<unknown> {
    return this.http.post<unknown>(`${this.base}/requisiciones/${id}/${action}`, null);
  }

  consultarDni(dni: string): Observable<DniConsultaResult> {
    return this.http.get<DniConsultaResult>(`${this.base}/consultas/dni/${encodeURIComponent(dni.trim())}`);
  }

  consultarRuc(ruc: string): Observable<RucConsultaResult> {
    return this.http.get<RucConsultaResult>(`${this.base}/consultas/ruc/${encodeURIComponent(ruc.trim())}`);
  }

  private params(query?: Query): HttpParams | undefined {
    if (!query) return undefined;
    return Object.entries(query).reduce((params, [key, value]) => {
      return value === null || value === undefined ? params : params.set(key, String(value));
    }, new HttpParams());
  }
}
