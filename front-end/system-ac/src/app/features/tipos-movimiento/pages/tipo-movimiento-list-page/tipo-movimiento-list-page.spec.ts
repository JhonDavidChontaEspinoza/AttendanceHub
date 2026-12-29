import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { describe, expect, it, vi } from 'vitest';
import { TipoMovimientoHttpRepository } from '../../data-access/tipo-movimiento-http.repository';
import { TipoMovimientoListPage } from './tipo-movimiento-list-page';

describe('TipoMovimientoListPage', () => {
  it('renderiza la tabla de tipos de movimiento y traduce su naturaleza', () => {
    const repoMock = {
      getAll: vi.fn(() =>
        of([{ id: 1, codigo: 'COMPRA', nombre: 'Compra local', naturaleza: 'ENTRADA' }])
      ),
    };

    TestBed.configureTestingModule({
      imports: [TipoMovimientoListPage],
      providers: [{ provide: TipoMovimientoHttpRepository, useValue: repoMock }],
    });

    const fixture = TestBed.createComponent(TipoMovimientoListPage);
    fixture.detectChanges();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('Tipos de movimiento');
    expect(text).toContain('Compra local');
    expect(text).toContain('Entrada');
  });
});
