import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import { TipoMovimientoHttpRepository } from './tipo-movimiento-http.repository';

describe('TipoMovimientoHttpRepository', () => {
  let repository: TipoMovimientoHttpRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    repository = TestBed.inject(TipoMovimientoHttpRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('obtiene la lista de tipos de movimiento desde /api/v1/tipos-movimiento', () => {
    let result: unknown;
    repository.getAll().subscribe((items) => (result = items));

    const req = http.expectOne(`${SYSTEM_API_BASE_URL}/tipos-movimiento`);
    expect(req.request.method).toBe('GET');
    req.flush({
      items: [{ id: 1, codigo: 'COMPRA', nombre: 'Compra local', naturaleza: 'ENTRADA' }],
    });

    expect(result).toEqual([
      { id: 1, codigo: 'COMPRA', nombre: 'Compra local', naturaleza: 'ENTRADA' },
    ]);
  });
});
