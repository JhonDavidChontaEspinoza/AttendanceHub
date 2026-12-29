import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import { AlmacenHttpRepository } from './almacen-http.repository';

describe('AlmacenHttpRepository', () => {
  let repository: AlmacenHttpRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    repository = TestBed.inject(AlmacenHttpRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('obtiene la lista paginada de almacenes desde /api/v1/almacenes', () => {
    let result: unknown;
    repository.getAll().subscribe((items) => (result = items));

    const req = http.expectOne(`${SYSTEM_API_BASE_URL}/almacenes?page=1&pageSize=100`);
    expect(req.request.method).toBe('GET');
    req.flush({
      page: 1,
      pageSize: 100,
      total: 1,
      items: [{ id: 1, nombre: 'Principal', codigoSunat: '0001', activo: true }],
    });

    expect(result).toEqual([{ id: 1, nombre: 'Principal', codigoSunat: '0001', activo: true }]);
  });

  it('envía POST a /api/v1/almacenes con nombre y codigoSunat', () => {
    repository.create({ nombre: 'Secundario', codigoSunat: '0002' }).subscribe();

    const req = http.expectOne(`${SYSTEM_API_BASE_URL}/almacenes`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ nombre: 'Secundario', codigoSunat: '0002' });
    req.flush({ id: 2, nombre: 'Secundario', codigoSunat: '0002' });
  });
});
