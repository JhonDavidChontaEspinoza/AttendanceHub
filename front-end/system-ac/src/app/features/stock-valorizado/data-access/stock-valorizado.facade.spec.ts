import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { describe, expect, it, vi } from 'vitest';
import { StockValorizadoFacade } from './stock-valorizado.facade';
import { StockValorizadoHttpRepository } from './stock-valorizado-http.repository';

describe('StockValorizadoFacade', () => {
  it('loads stock valorizado items and calculates metrics', () => {
    const mockRepo = {
      getStockValorizado: vi.fn().mockReturnValue(
        of({
          totalValorizadoGlobal: 4610.2,
          totalStockGlobal: 155,
          totalProductos: 7,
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
        })
      ),
    };

    TestBed.configureTestingModule({
      providers: [
        StockValorizadoFacade,
        { provide: StockValorizadoHttpRepository, useValue: mockRepo },
      ],
    });

    const facade = TestBed.inject(StockValorizadoFacade);
    facade.load();

    expect(facade.items().length).toBe(1);
    expect(facade.totalValorizado()).toBe(4610.2);
    expect(facade.totalStock()).toBe(155);
    expect(facade.totalProductos()).toBe(7);
  });
});
