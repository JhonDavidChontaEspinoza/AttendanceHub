import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { API_BASE_URL, TENANT_ID } from '../../../core/api.config';
import { UsuarioHttpRepository } from './usuario-http.repository';

describe('UsuarioHttpRepository', () => {
  let repo: UsuarioHttpRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), UsuarioHttpRepository],
    });
    repo = TestBed.inject(UsuarioHttpRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('fetches users with tenant header and unwraps Result envelope', () => {
    const users = [{ id: 'u1', userName: 'pgonzales', email: 'p@x.com', roles: ['Employee'] }];
    let actual: unknown;

    repo.getAll().subscribe((res) => (actual = res));

    const req = http.expectOne(`${API_BASE_URL}/User`);
    expect(req.request.method).toBe('GET');
    expect(req.request.headers.get('X-Tenant-Code')).toBe(TENANT_ID);
    req.flush({ data: users, status: 1 });

    expect(actual).toEqual(users);
  });

  it('fetches roles scoped by the environment tenantId', () => {
    const roles = [{ id: 'r1', keyName: 'Employee', name: 'Empleado' }];
    let actual: unknown;

    repo.getRolesByTenant().subscribe((res) => (actual = res));

    const req = http.expectOne(`${API_BASE_URL}/Roles/by-tenant/${TENANT_ID}`);
    expect(req.request.method).toBe('GET');
    expect(req.request.headers.get('X-Tenant-Code')).toBe(TENANT_ID);
    req.flush(roles);

    expect(actual).toEqual(roles);
  });

  it('creates, updates and deletes users with the tenant header', () => {
    repo
      .create({
        userName: 'pgonzales',
        email: 'p@x.com',
        password: 'Password123!',
        roles: ['Employee'],
      })
      .subscribe();
    const postReq = http.expectOne(`${API_BASE_URL}/User`);
    expect(postReq.request.method).toBe('POST');
    expect(postReq.request.headers.get('X-Tenant-Code')).toBe(TENANT_ID);
    postReq.flush({ data: { id: 'u1', userName: 'pgonzales', email: 'p@x.com', roles: ['Employee'] } });

    repo
      .update('u1', {
        userName: 'pgonzales',
        email: 'p@x.com',
        roles: ['Employee'],
        password: null,
      })
      .subscribe();
    const putReq = http.expectOne(`${API_BASE_URL}/User/u1`);
    expect(putReq.request.method).toBe('PUT');
    expect(putReq.request.headers.get('X-Tenant-Code')).toBe(TENANT_ID);
    putReq.flush({ data: { id: 'u1', userName: 'pgonzales', email: 'p@x.com', roles: ['Employee'] } });

    repo.delete('u1').subscribe();
    const delReq = http.expectOne(`${API_BASE_URL}/User/u1`);
    expect(delReq.request.method).toBe('DELETE');
    expect(delReq.request.headers.get('X-Tenant-Code')).toBe(TENANT_ID);
    delReq.flush(null, { status: 204, statusText: 'No Content' });
  });
});
