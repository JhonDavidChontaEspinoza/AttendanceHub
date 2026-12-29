import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { Producto } from '../models/producto.model';
import { ProductoHttpRepository } from './producto-http.repository';
import { ProductoFacade } from './producto.facade';

describe('ProductoFacade', () => {
  const mockProductos: Producto[] = [
    {
      id: 1,
      codigo: '001020100000',
      nombre: 'KION',
      precio: 9,
      unidadMedidaId: 1,
      unidadMedida: 'Kg',
      categoriaId: 1,
      categoria: 'Verduras',
      activo: true,
    },
  ];

  const repositoryMock = {
    getAll: vi.fn(() => of(mockProductos)),
    getUnidadesMedida: vi.fn(() =>
      of([{ id: 1, codigoSunat: 'KGM', codigoComercial: 'Kg', nombre: 'Kilogramo' }])
    ),
    getCategorias: vi.fn(() => of([{ id: 1, nombre: 'Verduras' }])),
    checkImportAvailability: vi.fn(() =>
      of({ puedeImportar: true, totalProductos: 0, totalMovimientos: 0 })
    ),
    create: vi.fn(() => of(mockProductos[0])),
    update: vi.fn(() => of(mockProductos[0])),
    delete: vi.fn(() => of(void 0)),
    importInitialKardex: vi.fn(() =>
      of({
        totalProductos: 1,
        totalUnidadesMedidaCreadas: 0,
        totalLineasKardex: 1,
        totalValorizado: 18,
        movimientoId: 10,
        mensaje: 'Importación exitosa',
      })
    ),
  };

  let facade: ProductoFacade;

  beforeEach(() => {
    vi.clearAllMocks();
    TestBed.configureTestingModule({
      providers: [
        ProductoFacade,
        { provide: ProductoHttpRepository, useValue: repositoryMock },
      ],
    });
    facade = TestBed.inject(ProductoFacade);
  });

  it('carga productos, catálogos y disponibilidad de importación desde ProductoHttpRepository', () => {
    facade.loadInitialData();

    expect(repositoryMock.getAll).toHaveBeenCalledOnce();
    expect(repositoryMock.getUnidadesMedida).toHaveBeenCalledOnce();
    expect(repositoryMock.getCategorias).toHaveBeenCalledOnce();
    expect(repositoryMock.checkImportAvailability).toHaveBeenCalledOnce();
    expect(facade.productos()).toEqual(mockProductos);
    expect(facade.canImportKardex()).toBe(true);
    expect(facade.unidadMedidaOptions()).toEqual([{ value: 1, label: 'Kg' }]);
    expect(facade.categoriaOptions()).toEqual([{ value: 1, label: 'Verduras' }]);
  });

  it('valida códigos duplicados antes de guardar', () => {
    facade.loadInitialData();
    const onSuccess = vi.fn();

    facade.save(
      { codigo: '001020100000', nombre: 'KION 2', precio: 10, unidadMedidaId: 1, categoriaId: 1 },
      null,
      onSuccess
    );

    expect(facade.formError()).toContain('Ya existe un registro con código');
    expect(repositoryMock.create).not.toHaveBeenCalled();
    expect(onSuccess).not.toHaveBeenCalled();
  });

  it('crea un nuevo producto cuando el código es único y recarga la lista', () => {
    facade.loadInitialData();
    const onSuccess = vi.fn();

    facade.save(
      { codigo: '001020900000', nombre: 'RABANITO', precio: 4, unidadMedidaId: 1, categoriaId: 1 },
      null,
      onSuccess
    );

    expect(repositoryMock.create).toHaveBeenCalledWith({
      codigo: '001020900000',
      nombre: 'RABANITO',
      precio: 4,
      unidadMedidaId: 1,
      categoriaId: 1,
    });
    expect(onSuccess).toHaveBeenCalledOnce();
  });

  it('actualiza la paginación y recarga los productos con la página solicitada', () => {
    facade.setPagination({ pageIndex: 2, pageSize: 25 });

    expect(repositoryMock.getAll).toHaveBeenCalledWith(3, 25);
    expect(facade.pageIndex()).toBe(2);
    expect(facade.pageSize()).toBe(25);
  });
});
