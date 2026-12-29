import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import { CategoriaHttpRepository } from './categoria-http.repository';

describe('CategoriaHttpRepository', () => {
  let repository: CategoriaHttpRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    repository = TestBed.inject(CategoriaHttpRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('obtiene la lista paginada de categorías desde /api/v1/categorias', () => {
    let result: unknown;
    repository.getAll().subscribe((items) => (result = items));

    const req = http.expectOne(`${SYSTEM_API_BASE_URL}/categorias?page=1&pageSize=100`);
    expect(req.request.method).toBe('GET');
    req.flush({
      page: 1,
      pageSize: 100,
      total: 1,
      items: [{ id: 1, nombre: 'Verduras', descripcion: 'Frescos', activo: true }],
    });

    expect(result).toEqual([{ id: 1, nombre: 'Verduras', descripcion: 'Frescos', activo: true }]);
  });

  it('envía POST a /api/v1/categorias con descripción nullable', () => {
    repository.create({ nombre: 'Carnes', descripcion: null }).subscribe();

    const req = http.expectOne(`${SYSTEM_API_BASE_URL}/categorias`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ nombre: 'Carnes', descripcion: null });
    req.flush({ id: 2, nombre: 'Carnes', descripcion: null });
  });
});
