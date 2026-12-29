import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { API_BASE_URL, SYSTEM_API_BASE_URL, TENANT_ID } from './api.config';
import { authInterceptor } from './auth.interceptor';
import { AuthPermission, AuthService } from './auth.service';

const future = () => new Date(Date.now() + 3600_000).toISOString();
const samplePermissions: AuthPermission[] = [
  {
    permissionId: 3001,
    keyName: 'Dashboard',
    icon: 'layout-dashboard',
    controlType: 'menu-left',
    path: '/dashboard',
    parentId: null,
    order: 1,
    children: [],
  },
  {
    permissionId: 3002,
    keyName: 'Inventory',
    icon: 'boxes',
    controlType: 'menu-left',
    path: '#',
    parentId: null,
    order: 2,
    children: [
      {
        permissionId: 3003,
        keyName: 'Warehouses',
        icon: 'warehouse',
        controlType: 'menu-left',
        path: '/inventario/almacenes',
        parentId: 3002,
        order: 1,
        children: [
          {
            permissionId: 3015,
            keyName: 'inventory_permissions.warehouses.create',
            icon: null,
            controlType: 'action',
            path: '/accion-no-menu',
            parentId: 3003,
            order: 1,
            children: [],
          },
        ],
      },
    ],
  },
];

const response = {
  accessToken: 'tok',
  expiration: future(),
  expirationInSeconds: 3600,
  roles: ['Admin'],
  path: '/',
  permissions: samplePermissions,
  email: 'admin@x.com',
};

describe('AuthService', () => {
  let service: AuthService;
  let http: HttpTestingController;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(withInterceptors([authInterceptor])), provideHttpClientTesting()],
    });
    service = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
  });

  it('logs in against the auth service with the tenant header', () => {
    service.login('admin', 'pw').subscribe();
    const req = http.expectOne(`${API_BASE_URL}/auth/login`);
    expect(req.request.headers.get('X-Tenant-Code')).toBe(TENANT_ID);
    expect(req.request.body).toEqual({ userName: 'admin', password: 'pw' });
    req.flush(response);
    expect(service.isAuthenticated()).toBe(true);
    expect(service.user()).toBe('admin@x.com');
  });

  it('rejects wrong credentials', () => {
    service.login('admin', 'x').subscribe({ error: () => {} });
    http.expectOne(`${API_BASE_URL}/auth/login`).flush({ message: 'x' }, { status: 401, statusText: 'Unauthorized' });
    expect(service.isAuthenticated()).toBe(false);
  });

  it('sends the bearer token on API calls', () => {
    service.login('admin', 'pw').subscribe();
    http.expectOne(`${API_BASE_URL}/auth/login`).flush(response);
    const client = TestBed.inject(HttpClient);
    client.get(`${API_BASE_URL}/me`).subscribe();
    const req = http.expectOne(`${API_BASE_URL}/me`);
    expect(req.request.headers.get('Authorization')).toBe('Bearer tok');
  });

  it('also attaches auth headers to the inventory API', () => {
    service.login('admin', 'pw').subscribe();
    http.expectOne(`${API_BASE_URL}/auth/login`).flush(response);
    const client = TestBed.inject(HttpClient);
    client.get(`${SYSTEM_API_BASE_URL}/productos?page=1&pageSize=100`).subscribe();
    const req = http.expectOne(`${SYSTEM_API_BASE_URL}/productos?page=1&pageSize=100`);
    expect(req.request.headers.get('Authorization')).toContain('tok');
    expect(req.request.headers.get('X-Tenant-Code')).toBe(TENANT_ID);
    req.flush([]);
  });

  it('logs out', () => {
    service.login('admin', 'pw').subscribe();
    http.expectOne(`${API_BASE_URL}/auth/login`).flush(response);
    service.logout();
    http.expectOne(`${API_BASE_URL}/auth/logout`).flush({});
    expect(service.isAuthenticated()).toBe(false);
  });

  it('validates allowed routes exclusively from menu-left permissions via canAccessRoute', () => {
    expect(service.canAccessRoute('/dashboard')).toBe(false);

    service.login('admin', 'pw').subscribe();
    http.expectOne(`${API_BASE_URL}/auth/login`).flush(response);

    expect(service.canAccessRoute('/dashboard')).toBe(true);
    expect(service.canAccessRoute('/inventario/almacenes')).toBe(true);
    expect(service.canAccessRoute('/inventario/almacenes?tab=1')).toBe(true);
    expect(service.canAccessRoute('/administracion/usuarios')).toBe(false);
    expect(service.canAccessRoute('#')).toBe(false);
    expect(service.canAccessRoute('/accion-no-menu')).toBe(false);
  });
});
