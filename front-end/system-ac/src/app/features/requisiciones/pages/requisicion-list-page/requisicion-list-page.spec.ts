import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { MasterDataService, StoreKey } from '../../../maestros/master-data.service';
import { RequisicionHttpRepository } from '../../data-access/requisicion-http.repository';
import { RequisicionListPage } from './requisicion-list-page';

describe('RequisicionListPage', () => {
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
        {
          provide: MasterDataService,
          useValue: {
            list: (store: StoreKey) => stores[store].asReadonly(),
            loadAll: () => of(void 0),
            presupuestoVigente: (operationId: number | null) => (operationId === 1 ? 5 : null),
          },
        },
        {
          provide: RequisicionHttpRepository,
          useValue: {
            list: () => of({ items: [] }),
            create: vi.fn(),
            changeStatus: vi.fn(),
            getById: vi.fn(),
          },
        },
      ],
    });
  });

  it('renders the page heading and opens the new requisition modal', () => {
    const fixture = TestBed.createComponent(RequisicionListPage);
    fixture.detectChanges();
    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelector('h1')?.textContent).toContain('Requisición de insumos');

    const newBtn = Array.from(el.querySelectorAll('button')).find((b) =>
      b.textContent?.includes('Nueva Requisición'),
    );
    newBtn?.click();
    fixture.detectChanges();
    expect(el.querySelector('#requisition-form-title')?.textContent).toContain('Nueva Requisición');
  });

  it('renders app-autocomplete for product selection in the detail table', () => {
    const fixture = TestBed.createComponent(RequisicionListPage);
    fixture.detectChanges();
    const el: HTMLElement = fixture.nativeElement;
    const newBtn = Array.from(el.querySelectorAll('button')).find((b) =>
      b.textContent?.includes('Nueva Requisición'),
    );
    newBtn?.click();
    fixture.detectChanges();

    const autocomplete = el.querySelector('app-autocomplete');
    expect(autocomplete).toBeTruthy();
  });
});
