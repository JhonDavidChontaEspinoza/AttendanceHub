import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { TipoMovimiento } from '../models/tipo-movimiento.model';
import { TipoMovimientoHttpRepository } from './tipo-movimiento-http.repository';
import { TipoMovimientoFacade } from './tipo-movimiento.facade';

describe('TipoMovimientoFacade', () => {
  const mockTipos: TipoMovimiento[] = [
    { id: 1, codigo: 'COMPRA', nombre: 'Compra local', naturaleza: 'ENTRADA' },
  ];

  const repositoryMock = {
    getAll: vi.fn(() => of(mockTipos)),
  };

  let facade: TipoMovimientoFacade;

  beforeEach(() => {
    vi.clearAllMocks();
    TestBed.configureTestingModule({
      providers: [
        TipoMovimientoFacade,
        { provide: TipoMovimientoHttpRepository, useValue: repositoryMock },
      ],
    });
    facade = TestBed.inject(TipoMovimientoFacade);
  });

  it('carga los tipos de movimiento desde TipoMovimientoHttpRepository', () => {
    facade.loadAll();

    expect(repositoryMock.getAll).toHaveBeenCalledOnce();
    expect(facade.tiposMovimiento()).toEqual(mockTipos);
  });
});
