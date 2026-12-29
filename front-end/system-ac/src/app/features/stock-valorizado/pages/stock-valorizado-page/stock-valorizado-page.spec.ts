import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { of } from 'rxjs';
import { describe, expect, it, vi } from 'vitest';
import { StockValorizadoHttpRepository } from '../../data-access/stock-valorizado-http.repository';
import { StockValorizadoPage } from './stock-valorizado-page';

describe('StockValorizadoPage', () => {
  it('renders page header and metric cards', () => {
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
            },
          ],
        })
      ),
    };

    TestBed.configureTestingModule({
      imports: [StockValorizadoPage],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: StockValorizadoHttpRepository, useValue: mockRepo },
      ],
    });

    const fixture = TestBed.createComponent(StockValorizadoPage);
    fixture.detectChanges();

    const el: HTMLElement = fixture.nativeElement;
    expect(el.textContent).toContain('Stock e Inventario Valorizado');
    expect(el.textContent).toContain('TOTAL COSTO VALORIZADO');
    expect(el.textContent).toContain('4,610.20');
    expect(el.textContent).toContain('KION');
    expect(el.textContent).toContain('001020100000');
  });
});
