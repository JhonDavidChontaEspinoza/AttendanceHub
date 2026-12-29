import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { MasterDataService, StoreKey } from '../../maestros/master-data.service';
import { RequisicionFacade } from './requisicion.facade';
import { RequisicionHttpRepository } from './requisicion-http.repository';

function createFacade(operationId: number | null = 1): RequisicionFacade {
  const facade = TestBed.inject(RequisicionFacade);
  facade.details.update((d) => ({ ...d, operationId, productionDate: '2026-11-02' }));
  return facade;
}

describe('RequisicionFacade (RQ vicus.xlsx)', () => {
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

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        RequisicionFacade,
        {
          provide: MasterDataService,
          useValue: {
            list: (store: StoreKey) => stores[store].asReadonly(),
            presupuestoVigente: (operationId: number | null) => (operationId === 1 ? 5 : null),
          },
        },
        {
          provide: RequisicionHttpRepository,
          useValue: {
            list: vi.fn(),
            create: vi.fn(),
            changeStatus: vi.fn(),
            getById: vi.fn(),
          },
        },
      ],
    });
  });

  it('matches the Excel totals and per-serving costs', () => {
    const facade = createFacade();
    const line = {
      id: 1,
      productId: 1,
      code: '001020200001',
      description: 'AJO NAPURI',
      unit: 'Kg',
      price: 12.99,
      quantities: { desayuno: 10, almuerzo: 50, cena: 60 },
    };
    facade.lines.set([line]);

    const [breakfast, lunch, dinner] = facade.summaries();
    expect(breakfast.operationalTotal).toBeCloseTo(129.9, 6);
    expect(lunch.operationalTotal).toBeCloseTo(649.5, 6);
    expect(dinner.operationalTotal).toBeCloseTo(779.4, 6);
    expect(facade.totalCost()).toBeCloseTo(1558.8, 6);
    expect(breakfast.operationalPerServing).toBeCloseTo(0.72167, 4);
    expect(lunch.operationalPerServing).toBeCloseTo(3.60833, 4);
    expect(dinner.operationalPerServing).toBeCloseTo(4.33, 6);
    expect(facade.lineQuantity(line)).toBe(120);
    expect([breakfast, lunch, dinner].some((meal) => meal.exceedsBudget)).toBe(false);
  });

  it('flags a meal whose operational cost per serving exceeds the budget', () => {
    const facade = createFacade();
    facade.lines.set([
      {
        id: 1,
        productId: 1,
        code: '',
        description: 'X',
        unit: 'Kg',
        price: 13,
        quantities: { desayuno: 70, almuerzo: null, cena: null },
      },
    ]);
    expect(facade.summaries()[0].exceedsBudget).toBe(true);
  });

  it('reports a missing budget when no operation is selected', () => {
    const facade = createFacade(null);
    expect(facade.summaries().every((meal) => meal.missingBudget && meal.budgetPerServing === null)).toBe(true);
  });
});
