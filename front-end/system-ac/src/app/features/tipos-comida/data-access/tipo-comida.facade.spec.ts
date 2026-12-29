import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { TipoComida } from '../models/tipo-comida.model';
import { TipoComidaHttpRepository } from './tipo-comida-http.repository';
import { TipoComidaFacade } from './tipo-comida.facade';

describe('TipoComidaFacade', () => {
  const mockTipos: TipoComida[] = [
    { id: 1, codigo: 'DESAYUNO', nombre: 'Desayuno' },
    { id: 2, codigo: 'ALMUERZO', nombre: 'Almuerzo' },
  ];

  const repositoryMock = {
    getAll: vi.fn(() => of(mockTipos)),
  };

  let facade: TipoComidaFacade;

  beforeEach(() => {
    vi.clearAllMocks();
    TestBed.configureTestingModule({
      providers: [
        TipoComidaFacade,
        { provide: TipoComidaHttpRepository, useValue: repositoryMock },
      ],
    });
    facade = TestBed.inject(TipoComidaFacade);
  });

  it('carga los tipos de comida desde TipoComidaHttpRepository', () => {
    facade.loadAll();

    expect(repositoryMock.getAll).toHaveBeenCalledOnce();
    expect(facade.tiposComida()).toEqual(mockTipos);
  });
});
