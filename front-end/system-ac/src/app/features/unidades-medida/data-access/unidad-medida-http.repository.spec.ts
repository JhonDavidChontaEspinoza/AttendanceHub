import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import { UnidadMedidaHttpRepository } from './unidad-medida-http.repository';

describe('UnidadMedidaHttpRepository', () => {
  let repository: UnidadMedidaHttpRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    repository = TestBed.inject(UnidadMedidaHttpRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('obtiene la lista paginada de unidades de medida desde /api/v1/unidades-medida', () => {
    let result: unknown;
    repository.getAll().subscribe((items) => (result = items));

    const req = http.expectOne(`${SYSTEM_API_BASE_URL}/unidades-medida?page=1&pageSize=100`);
    expect(req.request.method).toBe('GET');
    req.flush({
      page: 1,
      pageSize: 100,
      total: 1,
      items: [
        { id: 1, codigoSunat: 'KGM', codigoComercial: 'KG', nombre: 'Kilogramo', activo: true },
      ],
    });

    expect(result).toEqual([
      { id: 1, codigoSunat: 'KGM', codigoComercial: 'KG', nombre: 'Kilogramo', activo: true },
    ]);
  });
});
