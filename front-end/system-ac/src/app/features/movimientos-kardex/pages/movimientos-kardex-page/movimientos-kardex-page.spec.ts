import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { MasterDataService, StoreKey } from '../../../maestros/master-data.service';
import { MovimientoKardexHttpRepository } from '../../data-access/movimiento-kardex-http.repository';
import { MovimientosKardexPage } from './movimientos-kardex-page';

describe('MovimientosKardexPage', () => {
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
          },
        },
        {
          provide: MovimientoKardexHttpRepository,
          useValue: {
            registerEntry: vi.fn(),
            registerAdjustment: vi.fn(),
            registerTransfer: vi.fn(),
            getKardex: vi.fn(),
            closePeriod: vi.fn(),
          },
        },
      ],
    });
  });

  it('renders the 3 inventory tabs and switches between them', () => {
    const fixture = TestBed.createComponent(MovimientosKardexPage);
    fixture.detectChanges();
    const el: HTMLElement = fixture.nativeElement;
    expect(el.querySelector('h1')?.textContent).toContain('Movimientos, Kardex y listas de precio');
    expect(el.querySelector('#panel-movements')).toBeTruthy();

    const kardexTab = el.querySelector<HTMLButtonElement>('#tab-kardex');
    kardexTab?.click();
    fixture.detectChanges();
    expect(el.querySelector('#panel-kardex')).toBeTruthy();

    const periodTab = el.querySelector<HTMLButtonElement>('#tab-period');
    periodTab?.click();
    fixture.detectChanges();
    expect(el.querySelector('#panel-period')).toBeTruthy();
  });

  it('renders app-autocomplete for product selection in movement lines', () => {
    const fixture = TestBed.createComponent(MovimientosKardexPage);
    fixture.detectChanges();
    const el: HTMLElement = fixture.nativeElement;
    const movementAutocomplete = el.querySelector('#panel-movements app-autocomplete');
    expect(movementAutocomplete).toBeTruthy();
  });

  it('populates filter-from and filter-to date pickers with the current month range', () => {
    const fixture = TestBed.createComponent(MovimientosKardexPage);
    fixture.detectChanges();
    const el: HTMLElement = fixture.nativeElement;
    const kardexTab = el.querySelector<HTMLButtonElement>('#tab-kardex');
    kardexTab?.click();
    fixture.detectChanges();

    const fromInput = el.querySelector('#filter-from input') as HTMLInputElement;
    const toInput = el.querySelector('#filter-to input') as HTMLInputElement;

    expect(fromInput?.value).toMatch(/^01\/\d{2}\/\d{4}$/);
    expect(toInput?.value).toMatch(/^\d{2}\/\d{2}\/\d{4}$/);
  });
});
