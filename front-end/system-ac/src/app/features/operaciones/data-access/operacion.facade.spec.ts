import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { Operacion } from '../models/operacion.model';
import { OperacionHttpRepository } from './operacion-http.repository';
import { OperacionFacade } from './operacion.facade';

describe('OperacionFacade', () => {
  const mockOperaciones: Operacion[] = [
    { id: 1, codigo: 'OPE-001', nombre: 'Campamento Minero Sur', activo: true },
  ];

  const repositoryMock = {
    getAll: vi.fn(() => of(mockOperaciones)),
    create: vi.fn(() => of(mockOperaciones[0])),
    update: vi.fn(() => of(mockOperaciones[0])),
    delete: vi.fn(() => of(void 0)),
  };

  let facade: OperacionFacade;

  beforeEach(() => {
    vi.clearAllMocks();
    TestBed.configureTestingModule({
      providers: [
        OperacionFacade,
        { provide: OperacionHttpRepository, useValue: repositoryMock },
      ],
    });
    facade = TestBed.inject(OperacionFacade);
  });

  it('carga las operaciones y valida códigos duplicados', () => {
    facade.loadAll();
    expect(facade.operaciones()).toEqual(mockOperaciones);

    const onSuccess = vi.fn();
    facade.save({ codigo: 'ope-001', nombre: 'Otra' }, null, onSuccess);

    expect(facade.formError()).toContain('Ya existe un registro con código');
    expect(repositoryMock.create).not.toHaveBeenCalled();
  });
});
