import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, map } from 'rxjs';
import { API_BASE_URL, TENANT_ID } from '../../../core/api.config';
import {
  PermissionTreeNode,
  RolOption,
  UpdateRolePermissionsPayload,
} from '../models/permiso.model';

interface ResultEnvelope<T> {
  data?: T;
}

interface PermissionsPayload {
  permissions?: PermissionTreeNode[];
}

function unwrapPermissions(
  response: ResultEnvelope<PermissionsPayload | PermissionTreeNode[]> | PermissionsPayload | PermissionTreeNode[]
): PermissionTreeNode[] {
  const inner =
    response && typeof response === 'object' && !Array.isArray(response) && 'data' in response
      ? (response as ResultEnvelope<PermissionsPayload | PermissionTreeNode[]>).data
      : response;

  if (Array.isArray(inner)) return inner;
  if (inner && typeof inner === 'object' && Array.isArray((inner as PermissionsPayload).permissions)) {
    return (inner as PermissionsPayload).permissions!;
  }
  return [];
}

@Injectable({ providedIn: 'root' })
export class PermisoHttpRepository {
  private readonly http = inject(HttpClient);
  private readonly permissionsUrl = `${API_BASE_URL}/Permissions`;
  private readonly rolesUrl = `${API_BASE_URL}/Roles`;

  private tenantHeaders(): HttpHeaders {
    return new HttpHeaders({ 'X-Tenant-Code': TENANT_ID });
  }

  getRolesByTenant(tenantId: string = TENANT_ID): Observable<RolOption[]> {
    return this.http.get<RolOption[]>(`${this.rolesUrl}/by-tenant/${tenantId}`, {
      headers: this.tenantHeaders(),
    });
  }

  getAllPermissions(): Observable<PermissionTreeNode[]> {
    return this.http
      .get<ResultEnvelope<PermissionsPayload> | PermissionsPayload>(this.permissionsUrl, {
        headers: this.tenantHeaders(),
      })
      .pipe(map((res) => unwrapPermissions(res)));
  }

  getPermissionsByRole(roleId: string): Observable<PermissionTreeNode[]> {
    const params = new HttpParams().set('rolIds', roleId);
    return this.http
      .get<ResultEnvelope<PermissionsPayload> | PermissionsPayload>(
        `${this.permissionsUrl}/by-rolIds`,
        {
          headers: this.tenantHeaders(),
          params,
        }
      )
      .pipe(map((res) => unwrapPermissions(res)));
  }

  updateRolePermissions(payload: UpdateRolePermissionsPayload): Observable<boolean> {
    return this.http
      .put<ResultEnvelope<boolean | null> | boolean>(
        `${this.permissionsUrl}/update-role-permissions`,
        payload,
        { headers: this.tenantHeaders() }
      )
      .pipe(
        map((res) => {
          if (typeof res === 'boolean') return res;
          if (res && typeof res === 'object' && 'data' in res) return Boolean(res.data ?? true);
          return true;
        })
      );
  }
}
