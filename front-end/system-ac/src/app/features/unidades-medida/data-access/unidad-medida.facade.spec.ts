import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { UnidadMedida } from '../models/unidad-medida.model';
import { UnidadMedidaHttpRepository } from './unidad-medida-http.repository';
import { UnidadMedidaFacade } from './unidad-medida.facade';

describe('UnidadMedidaFacade', () => {
  const mockUnidades: UnidadMedida[] = [
    { id: 1, codigoSunat: 'KGM', codigoComercial: 'KG', nombre: 'Kilogramo', activo: true },
  ];

  const repositoryMock = {
    getAll: vi.fn(() => of(mockUnidades)),
    create: vi.fn(() => of(mockUnidades[0])),
    update: vi.fn(() => of(mockUnidades[0])),
    delete: vi.fn(() => of(void 0)),
  };

  let facade: UnidadMedidaFacade;

  beforeEach(() => {
    vi.clearAllMocks();
    TestBed.configureTestingModule({
      providers: [
        UnidadMedidaFacade,
        { provide: UnidadMedidaHttpRepository, useValue: repositoryMock },
      ],
    });
    facade = TestBed.inject(UnidadMedidaFacade);
  });

  it('carga las unidades de medida y valida duplicados por codigoSunat', () => {
    facade.loadAll();
    expect(facade.unidades()).toEqual(mockUnidades);

    const onSuccess = vi.fn();
    facade.save(
      { codigoSunat: 'kgm', codigoComercial: 'KG2', nombre: 'Otro' },
      null,
      onSuccess
    );

    expect(facade.formError()).toContain('Ya existe un registro con código SUNAT');
    expect(repositoryMock.create).not.toHaveBeenCalled();
  });
});
