import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { MasterDataService, StoreKey } from '../../maestros/master-data.service';
import { MovimientoKardexFacade } from './movimiento-kardex.facade';
import { MovimientoKardexHttpRepository } from './movimiento-kardex-http.repository';

describe('MovimientoKardexFacade', () => {
  const stores = {
    almacenes: signal([]),
    categorias: signal([]),
    productos: signal([]),
    unidadesMedida: signal([]),
    operaciones: signal([]),
    tiposComida: signal([]),
    tiposMovimiento: signal([]),
    presupuestos: signal([]),
  } satisfies Record<StoreKey, ReturnType<typeof signal<never[]>>>;

  const repoMock = {
    registerEntry: vi.fn(),
    registerAdjustment: vi.fn(),
    registerTransfer: vi.fn(),
    getKardex: vi.fn(),
    closePeriod: vi.fn(),
  };

  beforeEach(() => {
    vi.clearAllMocks();
    TestBed.configureTestingModule({
      providers: [
        MovimientoKardexFacade,
        {
          provide: MasterDataService,
          useValue: {
            list: (store: StoreKey) => stores[store].asReadonly(),
            loadAll: () => of(void 0),
          },
        },
        {
          provide: MovimientoKardexHttpRepository,
          useValue: repoMock,
        },
      ],
    });
  });

  it('validates movement fields before calling the repository', () => {
    const facade = TestBed.inject(MovimientoKardexFacade);
    facade.saveMovement();
    expect(facade.movementError()).toContain('Completa la fecha, documento y almacén');
    expect(repoMock.registerEntry).not.toHaveBeenCalled();
  });

  it('registers an entry movement and resets lines on success', () => {
    repoMock.registerEntry.mockReturnValue(of({}));
    const facade = TestBed.inject(MovimientoKardexFacade);
    facade.warehouseId.set(1);
    facade.document.set('DOC-001');
    facade.movementLines.set([{ id: 1, productId: 5, quantity: 10, unitCost: 4.5 }]);

    facade.saveMovement();

    expect(repoMock.registerEntry).toHaveBeenCalled();
    expect(facade.movementSuccess()).toContain('El movimiento se registró correctamente');
    expect(facade.document()).toBe('');
  });

  it('validates and closes the accounting period', () => {
    repoMock.closePeriod.mockReturnValue(of({}));
    const facade = TestBed.inject(MovimientoKardexFacade);
    facade.setPeriod('year', 2026);
    facade.setPeriod('month', 13);
    facade.closePeriod();
    expect(facade.periodError()).toContain('Ingresa un año y un mes válidos');

    facade.setPeriod('month', 11);
    facade.closePeriod();
    expect(repoMock.closePeriod).toHaveBeenCalledWith(2026, 11);
    expect(facade.periodMessage()).toContain('El periodo se cerró correctamente');
  });

  it('loads report with initial page 1 and default pageSize 10', () => {
    repoMock.getKardex.mockReturnValue(of({ total: 25, items: [] }));
    const facade = TestBed.inject(MovimientoKardexFacade);
    facade.loadReport();

    expect(repoMock.getKardex).toHaveBeenCalledWith('fisico', expect.objectContaining({
      page: 1,
      pageSize: 10,
    }));
    expect(facade.reportPageSize()).toBe(10);
    expect(facade.reportPageIndex()).toBe(0);
  });

  it('initializes filterFrom and filterTo with the first and last day of current month', () => {
    const facade = TestBed.inject(MovimientoKardexFacade);
    expect(facade.filterFrom()).toMatch(/^\d{4}-\d{2}-01$/);
    expect(facade.filterTo()).toMatch(/^\d{4}-\d{2}-\d{2}$/);
    expect(facade.filterFrom() <= facade.filterTo()).toBe(true);
  });
});
