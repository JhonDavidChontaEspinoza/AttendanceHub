import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import { OperacionHttpRepository } from './operacion-http.repository';

describe('OperacionHttpRepository', () => {
  let repository: OperacionHttpRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    repository = TestBed.inject(OperacionHttpRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('obtiene la lista paginada de operaciones desde /api/v1/operaciones', () => {
    let result: unknown;
    repository.getAll().subscribe((items) => (result = items));

    const req = http.expectOne(`${SYSTEM_API_BASE_URL}/operaciones?page=1&pageSize=100`);
    expect(req.request.method).toBe('GET');
    req.flush({
      page: 1,
      pageSize: 100,
      total: 1,
      items: [{ id: 1, codigo: 'OPE-001', nombre: 'Campamento Minero Sur', activo: true }],
    });

    expect(result).toEqual([
      { id: 1, codigo: 'OPE-001', nombre: 'Campamento Minero Sur', activo: true },
    ]);
  });
});
