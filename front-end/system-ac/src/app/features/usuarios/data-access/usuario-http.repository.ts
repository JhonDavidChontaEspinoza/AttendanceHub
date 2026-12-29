import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { API_BASE_URL, TENANT_ID } from '../../../core/api.config';
import {
  CreateUsuarioPayload,
  RoleCatalogItem,
  UpdateUsuarioPayload,
  Usuario,
} from '../models/usuario.model';

interface ResultEnvelope<T> {
  data?: T;
}

function unwrapData<T>(response: ResultEnvelope<T> | T): T {
  if (response && typeof response === 'object' && !Array.isArray(response) && 'data' in response) {
    return (response as ResultEnvelope<T>).data as T;
  }
  return response as T;
}

@Injectable({ providedIn: 'root' })
export class UsuarioHttpRepository {
  private readonly http = inject(HttpClient);
  private readonly usersUrl = `${API_BASE_URL}/User`;
  private readonly rolesUrl = `${API_BASE_URL}/Roles`;

  private tenantHeaders(): HttpHeaders {
    return new HttpHeaders({ 'X-Tenant-Code': TENANT_ID });
  }

  getAll(): Observable<Usuario[]> {
    return this.http
      .get<ResultEnvelope<Usuario[]> | Usuario[]>(this.usersUrl, { headers: this.tenantHeaders() })
      .pipe(map((res) => unwrapData(res) ?? []));
  }

  getById(id: string): Observable<Usuario> {
    return this.http
      .get<ResultEnvelope<Usuario> | Usuario>(`${this.usersUrl}/${id}`, {
        headers: this.tenantHeaders(),
      })
      .pipe(map((res) => unwrapData(res)));
  }

  create(payload: CreateUsuarioPayload): Observable<Usuario> {
    return this.http
      .post<ResultEnvelope<Usuario> | Usuario>(this.usersUrl, payload, {
        headers: this.tenantHeaders(),
      })
      .pipe(map((res) => unwrapData(res)));
  }

  update(id: string, payload: UpdateUsuarioPayload): Observable<Usuario> {
    return this.http
      .put<ResultEnvelope<Usuario> | Usuario>(`${this.usersUrl}/${id}`, payload, {
        headers: this.tenantHeaders(),
      })
      .pipe(map((res) => unwrapData(res)));
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.usersUrl}/${id}`, { headers: this.tenantHeaders() });
  }

  getRolesByTenant(tenantId: string = TENANT_ID): Observable<RoleCatalogItem[]> {
    return this.http
      .get<ResultEnvelope<RoleCatalogItem[]> | RoleCatalogItem[]>(
        `${this.rolesUrl}/by-tenant/${tenantId}`,
        { headers: this.tenantHeaders() }
      )
      .pipe(map((res) => unwrapData(res) ?? []));
  }
}
