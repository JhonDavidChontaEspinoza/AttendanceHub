import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { API_BASE_URL, TENANT_ID } from '../../../core/api.config';
import { CreateRolPayload, Rol, UpdateRolPayload } from '../models/rol.model';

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
export class RolHttpRepository {
  private readonly http = inject(HttpClient);
  private readonly rolesUrl = `${API_BASE_URL}/Roles`;

  private tenantHeaders(): HttpHeaders {
    return new HttpHeaders({ 'X-Tenant-Code': TENANT_ID });
  }

  getAllByTenant(tenantId: string = TENANT_ID): Observable<Rol[]> {
    return this.http
      .get<ResultEnvelope<Rol[]> | Rol[]>(`${this.rolesUrl}/by-tenant/${tenantId}`, {
        headers: this.tenantHeaders(),
      })
      .pipe(map((res) => unwrapData(res) ?? []));
  }

  getById(id: string): Observable<Rol> {
    return this.http
      .get<ResultEnvelope<Rol> | Rol>(`${this.rolesUrl}/${id}`, {
        headers: this.tenantHeaders(),
      })
      .pipe(map((res) => unwrapData(res)));
  }

  create(payload: CreateRolPayload): Observable<Rol> {
    return this.http.post<Rol>(this.rolesUrl, payload, {
      headers: this.tenantHeaders(),
    });
  }

  update(id: string, payload: UpdateRolPayload): Observable<void> {
    return this.http.put<void>(`${this.rolesUrl}/${id}`, payload, {
      headers: this.tenantHeaders(),
    });
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.rolesUrl}/${id}`, {
      headers: this.tenantHeaders(),
    });
  }
}
