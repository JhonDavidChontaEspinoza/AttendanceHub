import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { Categoria } from '../models/categoria.model';
import { CategoriaHttpRepository } from './categoria-http.repository';
import { CategoriaFacade } from './categoria.facade';

describe('CategoriaFacade', () => {
  const mockCategorias: Categoria[] = [
    { id: 1, nombre: 'Verduras', descripcion: 'Hortalizas y tubérculos', activo: true },
  ];

  const repositoryMock = {
    getAll: vi.fn(() => of(mockCategorias)),
    create: vi.fn(() => of(mockCategorias[0])),
    update: vi.fn(() => of(mockCategorias[0])),
    delete: vi.fn(() => of(void 0)),
  };

  let facade: CategoriaFacade;

  beforeEach(() => {
    vi.clearAllMocks();
    TestBed.configureTestingModule({
      providers: [
        CategoriaFacade,
        { provide: CategoriaHttpRepository, useValue: repositoryMock },
      ],
    });
    facade = TestBed.inject(CategoriaFacade);
  });

  it('carga las categorías desde CategoriaHttpRepository', () => {
    facade.loadAll();

    expect(repositoryMock.getAll).toHaveBeenCalledOnce();
    expect(facade.categorias()).toEqual(mockCategorias);
  });

  it('crea una categoría y recarga la lista', () => {
    const onSuccess = vi.fn();
    facade.save({ nombre: 'Abarrotes', descripcion: null }, null, onSuccess);

    expect(repositoryMock.create).toHaveBeenCalledWith({
      nombre: 'Abarrotes',
      descripcion: null,
    });
    expect(onSuccess).toHaveBeenCalledOnce();
    expect(repositoryMock.getAll).toHaveBeenCalledOnce();
  });
});
