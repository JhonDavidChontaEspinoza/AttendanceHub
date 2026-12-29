import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { API_BASE_URL, TENANT_ID } from '../../../core/api.config';
import { PermisoHttpRepository } from './permiso-http.repository';

describe('PermisoHttpRepository', () => {
  let repo: PermisoHttpRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), PermisoHttpRepository],
    });
    repo = TestBed.inject(PermisoHttpRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('loads roles by tenantId from environment', () => {
    const roles = [{ id: 'r1', keyName: 'Employee', name: 'Empleado' }];
    let actual: unknown;

    repo.getRolesByTenant().subscribe((res) => (actual = res));

    const req = http.expectOne(`${API_BASE_URL}/Roles/by-tenant/${TENANT_ID}`);
    expect(req.request.method).toBe('GET');
    expect(req.request.headers.get('X-Tenant-Code')).toBe(TENANT_ID);
    req.flush(roles);

    expect(actual).toEqual(roles);
  });

  it('loads all permissions and permissions by roleId, and updates role permissions', () => {
    const tree = [
      {
        id: 3001,
        title: 'Dashboard',
        icon: 'layout-dashboard',
        controlType: 'menu-left',
        parentId: null,
        order: 1,
        children: [],
      },
    ];
    let allActual: unknown;
    let roleActual: unknown;

    repo.getAllPermissions().subscribe((res) => (allActual = res));
    const allReq = http.expectOne(`${API_BASE_URL}/Permissions`);
    expect(allReq.request.method).toBe('GET');
    allReq.flush({ data: { permissions: tree } });
    expect(allActual).toEqual(tree);

    repo.getPermissionsByRole('role-1').subscribe((res) => (roleActual = res));
    const roleReq = http.expectOne(`${API_BASE_URL}/Permissions/by-rolIds?rolIds=role-1`);
    expect(roleReq.request.method).toBe('GET');
    roleReq.flush({ data: { permissions: tree } });
    expect(roleActual).toEqual(tree);

    repo.updateRolePermissions({ roleId: 'role-1', permissionIds: [3001] }).subscribe();
    const putReq = http.expectOne(`${API_BASE_URL}/Permissions/update-role-permissions`);
    expect(putReq.request.method).toBe('PUT');
    expect(putReq.request.body).toEqual({ roleId: 'role-1', permissionIds: [3001] });
    putReq.flush({ data: true });
  });
});
