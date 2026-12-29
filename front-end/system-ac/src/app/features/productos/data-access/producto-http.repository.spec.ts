import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import { ProductoHttpRepository } from './producto-http.repository';

describe('ProductoHttpRepository', () => {
  let repository: ProductoHttpRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    repository = TestBed.inject(ProductoHttpRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('desempaqueta la respuesta paginada de /api/v1/productos', () => {
    let result: unknown;
    repository.getAll().subscribe((items) => (result = items));

    const req = http.expectOne(`${SYSTEM_API_BASE_URL}/productos?page=1&pageSize=10`);
    expect(req.request.method).toBe('GET');
    req.flush({
      page: 1,
      pageSize: 10,
      total: 1,
      items: [
        {
          id: 1,
          codigo: '001020100000',
          nombre: 'KION',
          precio: 9,
          unidadMedidaId: 1,
          unidadMedida: 'Kg',
          categoriaId: 1,
          categoria: 'Verduras',
          activo: true,
        },
      ],
    });

    expect(result).toEqual({
      page: 1,
      pageSize: 10,
      total: 1,
      items: [
        {
          id: 1,
          codigo: '001020100000',
          nombre: 'KION',
          precio: 9,
          unidadMedidaId: 1,
          unidadMedida: 'Kg',
          categoriaId: 1,
          categoria: 'Verduras',
          activo: true,
        },
      ],
    });
  });

  it('consulta la disponibilidad de importación de Kardex', () => {
    let disp: unknown;
    repository.checkImportAvailability().subscribe((res) => (disp = res));

    const req = http.expectOne(`${SYSTEM_API_BASE_URL}/productos/importar-kardex/disponibilidad`);
    expect(req.request.method).toBe('GET');
    req.flush({ puedeImportar: true, totalProductos: 0, totalMovimientos: 0 });

    expect(disp).toEqual({ puedeImportar: true, totalProductos: 0, totalMovimientos: 0 });
  });
});
