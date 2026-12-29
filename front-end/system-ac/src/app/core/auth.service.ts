import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { API_BASE_URL } from './api.config';

const STORAGE_KEY = 'system-ac.session';

export interface AuthPermission {
  permissionId: number;
  keyName: string;
  icon: string | null;
  controlType: string;
  path: string;
  parentId: number | null;
  order: number;
  children: AuthPermission[];
}

export interface LoginResponse {
  accessToken: string;
  expiration: string;
  expirationInSeconds: number;
  roles: string[];
  path: string;
  permissions: AuthPermission[];
  email: string;
}

function normalizeRoutePath(raw: string | null | undefined): string {
  if (!raw) return '';
  const withoutQueryOrHash = raw.split(/[?#]/)[0].trim().toLowerCase();
  if (!withoutQueryOrHash) return '';
  const withLeadingSlash = withoutQueryOrHash.startsWith('/')
    ? withoutQueryOrHash
    : `/${withoutQueryOrHash}`;
  return withLeadingSlash.length > 1 && withLeadingSlash.endsWith('/')
    ? withLeadingSlash.slice(0, -1)
    : withLeadingSlash;
}

function collectAllowedMenuRoutes(permissions: readonly AuthPermission[]): string[] {
  const routes: string[] = [];
  const walk = (items: readonly AuthPermission[]) => {
    for (const perm of items) {
      if (perm.controlType?.toLowerCase() === 'menu-left') {
        const rawPath = perm.path?.trim() ?? '';
        if (rawPath && rawPath !== '#') {
          const normalized = normalizeRoutePath(rawPath);
          if (normalized && !routes.includes(normalized)) {
            routes.push(normalized);
          }
        }
        if (perm.children?.length) {
          walk(perm.children);
        }
      }
    }
  };
  walk(permissions);
  return routes;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly _session = signal<LoginResponse | null>(this.restore());

  readonly session = this._session.asReadonly();
  readonly user = computed(() => this._session()?.email ?? null);
  readonly token = computed(() => this._session()?.accessToken ?? null);
  readonly roles = computed(() => this._session()?.roles ?? []);
  readonly permissions = computed<AuthPermission[]>(() => this._session()?.permissions ?? []);
  readonly isAuthenticated = computed(() => {
    const s = this._session();
    return s !== null && new Date(s.expiration).getTime() > Date.now();
  });
  readonly allowedRoutes = computed<string[]>(() =>
    collectAllowedMenuRoutes(this.permissions())
  );
  readonly defaultRoute = computed<string>(() => {
    const routes = this.allowedRoutes();
    if (routes.includes('/dashboard')) return '/dashboard';
    return routes[0] ?? '/acceso-denegado';
  });

  canAccessRoute(routePath: string): boolean {
    if (!this.isAuthenticated()) return false;
    const target = normalizeRoutePath(routePath);
    if (!target) return false;
    const allowed = this.allowedRoutes();
    if (
      (target === '/inventario/stock-valorizado' &&
        (allowed.includes('/inventario/operaciones') ||
          allowed.includes('/inventario/productos') ||
          allowed.includes('/inventario/almacenes'))) ||
      ((target === '/asistencia/terminal' || target === '/maestros/empleados') &&
        (allowed.includes('/dashboard') || allowed.includes('/maestros/operaciones')))
    ) {
      return true;
    }
    return allowed.some(
      (a) => target === a || target.startsWith(`${a}/`)
    );
  }

  login(userName: string, password: string): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${API_BASE_URL}/auth/login`, { userName, password }, { withCredentials: true })
      .pipe(tap((res) => this.store(res)));
  }

  refresh(): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${API_BASE_URL}/auth/refresh`, {}, { withCredentials: true })
      .pipe(tap((res) => this.store(res)));
  }

  logout(): void {
    this.http.post(`${API_BASE_URL}/auth/logout`, {}, { withCredentials: true }).subscribe({ error: () => {} });
    this.clear();
  }

  clear(): void {
    sessionStorage.removeItem(STORAGE_KEY);
    this._session.set(null);
  }

  private store(res: LoginResponse): void {
    sessionStorage.setItem(STORAGE_KEY, JSON.stringify(res));
    this._session.set(res);
  }

  private restore(): LoginResponse | null {
    try {
      const raw = sessionStorage.getItem(STORAGE_KEY);
      return raw ? (JSON.parse(raw) as LoginResponse) : null;
    } catch {
      return null;
    }
  }
}
