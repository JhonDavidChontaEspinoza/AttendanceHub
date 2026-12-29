import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import { PresupuestoRacionHttpRepository } from './presupuesto-racion-http.repository';

describe('PresupuestoRacionHttpRepository', () => {
  let repository: PresupuestoRacionHttpRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    repository = TestBed.inject(PresupuestoRacionHttpRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('normaliza vigenteDesde y vigenteHasta a formato yyyy-MM-dd', () => {
    let result: unknown;
    repository.getAll().subscribe((items) => (result = items));

    const req = http.expectOne(`${SYSTEM_API_BASE_URL}/presupuestos-racion?page=1&pageSize=100`);
    expect(req.request.method).toBe('GET');
    req.flush({
      page: 1,
      pageSize: 100,
      total: 1,
      items: [
        {
          id: 1,
          operacionId: 1,
          operacion: 'Campamento',
          tipoComidaId: 1,
          tipoComida: 'Desayuno',
          monto: 5,
          vigenteDesde: '2026-11-01T00:00:00Z',
          vigenteHasta: null,
        },
      ],
    });

    expect(result).toEqual([
      {
        id: 1,
        operacionId: 1,
        operacion: 'Campamento',
        tipoComidaId: 1,
        tipoComida: 'Desayuno',
        monto: 5,
        vigenteDesde: '2026-11-01',
        vigenteHasta: null,
      },
    ]);
  });
});
