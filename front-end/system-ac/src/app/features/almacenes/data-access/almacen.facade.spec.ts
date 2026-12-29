import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { Almacen } from '../models/almacen.model';
import { AlmacenHttpRepository } from './almacen-http.repository';
import { AlmacenFacade } from './almacen.facade';

describe('AlmacenFacade', () => {
  const mockAlmacenes: Almacen[] = [
    { id: 1, nombre: 'Principal', codigoSunat: '0001', activo: true },
  ];

  const repositoryMock = {
    getAll: vi.fn(() => of(mockAlmacenes)),
    create: vi.fn(() => of(mockAlmacenes[0])),
    update: vi.fn(() => of(mockAlmacenes[0])),
    delete: vi.fn(() => of(void 0)),
  };

  let facade: AlmacenFacade;

  beforeEach(() => {
    vi.clearAllMocks();
    TestBed.configureTestingModule({
      providers: [
        AlmacenFacade,
        { provide: AlmacenHttpRepository, useValue: repositoryMock },
      ],
    });
    facade = TestBed.inject(AlmacenFacade);
  });

  it('carga los almacenes desde AlmacenHttpRepository', () => {
    facade.loadAll();

    expect(repositoryMock.getAll).toHaveBeenCalledOnce();
    expect(facade.almacenes()).toEqual(mockAlmacenes);
  });

  it('crea un almacén y recarga la lista', () => {
    const onSuccess = vi.fn();
    facade.save({ nombre: 'Campamento', codigoSunat: '0002' }, null, onSuccess);

    expect(repositoryMock.create).toHaveBeenCalledWith({
      nombre: 'Campamento',
      codigoSunat: '0002',
    });
    expect(onSuccess).toHaveBeenCalledOnce();
    expect(repositoryMock.getAll).toHaveBeenCalledOnce();
  });
});
