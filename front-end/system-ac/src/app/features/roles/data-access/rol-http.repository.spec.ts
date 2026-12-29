import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { API_BASE_URL, TENANT_ID } from '../../../core/api.config';
import { RolHttpRepository } from './rol-http.repository';

describe('RolHttpRepository', () => {
  let repo: RolHttpRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), RolHttpRepository],
    });
    repo = TestBed.inject(RolHttpRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('fetches roles by tenantId with tenant header', () => {
    const roles = [{ id: 'r1', keyName: 'Employee', name: 'Empleado' }];
    let actual: unknown;

    repo.getAllByTenant().subscribe((res) => (actual = res));

    const req = http.expectOne(`${API_BASE_URL}/Roles/by-tenant/${TENANT_ID}`);
    expect(req.request.method).toBe('GET');
    expect(req.request.headers.get('X-Tenant-Code')).toBe(TENANT_ID);
    req.flush(roles);

    expect(actual).toEqual(roles);
  });

  it('creates, updates with newKeyName, and deletes roles with tenant header', () => {
    repo
      .create({ keyName: 'Supervisor', translations: { es: 'Supervisor', en: 'Supervisor' } })
      .subscribe();
    const postReq = http.expectOne(`${API_BASE_URL}/Roles`);
    expect(postReq.request.method).toBe('POST');
    expect(postReq.request.headers.get('X-Tenant-Code')).toBe(TENANT_ID);
    expect(postReq.request.body).toEqual({
      keyName: 'Supervisor',
      translations: { es: 'Supervisor', en: 'Supervisor' },
    });
    postReq.flush({ id: 'r2', keyName: 'Supervisor', name: 'Supervisor' });

    repo
      .update('r2', { newKeyName: 'Auditor', translations: { es: 'Auditor' } })
      .subscribe();
    const putReq = http.expectOne(`${API_BASE_URL}/Roles/r2`);
    expect(putReq.request.method).toBe('PUT');
    expect(putReq.request.headers.get('X-Tenant-Code')).toBe(TENANT_ID);
    expect(putReq.request.body).toEqual({
      newKeyName: 'Auditor',
      translations: { es: 'Auditor' },
    });
    putReq.flush(null, { status: 204, statusText: 'No Content' });

    repo.delete('r2').subscribe();
    const delReq = http.expectOne(`${API_BASE_URL}/Roles/r2`);
    expect(delReq.request.method).toBe('DELETE');
    expect(delReq.request.headers.get('X-Tenant-Code')).toBe(TENANT_ID);
    delReq.flush(null, { status: 204, statusText: 'No Content' });
  });
});
