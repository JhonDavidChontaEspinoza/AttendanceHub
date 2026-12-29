import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { describe, expect, it } from 'vitest';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import { StockValorizadoHttpRepository } from './stock-valorizado-http.repository';

describe('StockValorizadoHttpRepository', () => {
  it('requests stock valorizado with filters', () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), StockValorizadoHttpRepository],
    });

    const repo = TestBed.inject(StockValorizadoHttpRepository);
    const http = TestBed.inject(HttpTestingController);

    repo.getStockValorizado({ almacenId: 1, search: 'kion' }).subscribe((res) => {
      expect(res.totalProductos).toBe(1);
      expect(res.items[0].codigo).toBe('001020100000');
    });

    const req = http.expectOne(`${SYSTEM_API_BASE_URL}/kardex/stock-valorizado?almacenId=1&search=kion`);
    expect(req.request.method).toBe('GET');
    req.flush({
      totalValorizadoGlobal: 18,
      totalStockGlobal: 2,
      totalProductos: 1,
      items: [
        {
          productoId: 1,
          codigo: '001020100000',
          descripcion: 'KION',
          udm: 'Kg',
          stockFisico: 2,
          costoUnitario: 9,
          totalCostoValorizado: 18,
          almacenId: 1,
          almacenNombre: 'Principal',
        },
      ],
    });
  });
});
