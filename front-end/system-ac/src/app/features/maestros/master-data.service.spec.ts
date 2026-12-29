import { TestBed } from '@angular/core/testing';
import { Observable, of, throwError } from 'rxjs';
import { SystemApiService } from '../../core/system-api.service';
import { apiRecords, MasterDataService } from './master-data.service';

describe('MasterDataService.presupuestoVigente', () => {
  let service: MasterDataService;
  const api = {
    listMaster: vi.fn((store: string, _query?: Record<string, unknown>): Observable<unknown> =>
      of(
        store === 'tiposComida'
          ? [
              { id: 1, codigo: 'DESAYUNO' },
              { id: 2, codigo: 'ALMUERZO' },
              { id: 3, codigo: 'CENA' },
            ]
          : store === 'presupuestos'
            ? [
                { id: 1, operacionId: 1, tipoComidaId: 1, monto: 5, vigenteDesde: '2023-01-01', vigenteHasta: '' },
                { id: 2, operacionId: 1, tipoComidaId: 2, monto: 5, vigenteDesde: '2023-01-01', vigenteHasta: '' },
                { id: 3, operacionId: 1, tipoComidaId: 3, monto: 5, vigenteDesde: '2023-01-01', vigenteHasta: '' },
              ]
            : [{ id: 1, codigo: '001', nombre: 'Verduras' }],
      ),
    ),
    createMaster: vi.fn(() => of({})),
    updateMaster: vi.fn(() => of({})),
    deleteMaster: vi.fn(() => of({})),
  };

  beforeEach(() => {
    api.listMaster.mockClear();
    TestBed.configureTestingModule({
      providers: [{ provide: SystemApiService, useValue: api }],
    });
    service = TestBed.inject(MasterDataService);
    service.load('tiposComida').subscribe();
    service.load('presupuestos').subscribe();
  });

  it('returns the budget inside an open-ended range', () => {
    expect(service.presupuestoVigente(1, 'DESAYUNO', '2026-11-02')).toBe(5);
  });

  it('returns the budget on the first day of the range', () => {
    expect(service.presupuestoVigente(1, 'CENA', '2023-01-01')).toBe(5);
  });

  it('returns null before the range starts, for unknown operation or meal', () => {
    expect(service.presupuestoVigente(1, 'CENA', '2022-12-31')).toBeNull();
    expect(service.presupuestoVigente(99, 'CENA', '2026-11-02')).toBeNull();
    expect(service.presupuestoVigente(null, 'CENA', '2026-11-02')).toBeNull();
    expect(service.presupuestoVigente(1, 'MERIENDA', '2026-11-02')).toBeNull();
  });

  it('respects the end date inclusively', () => {
    api.listMaster.mockImplementation((store: string) =>
      of(
        store === 'tiposComida'
          ? [{ id: 1, codigo: 'DESAYUNO' }]
          : [{ id: 1, operacionId: 1, tipoComidaId: 1, monto: 5, vigenteDesde: '2023-01-01', vigenteHasta: '2023-12-31' }],
      ),
    );
    service.load('presupuestos').subscribe();
    expect(service.presupuestoVigente(1, 'DESAYUNO', '2023-12-31')).toBe(5);
    expect(service.presupuestoVigente(1, 'DESAYUNO', '2024-01-01')).toBeNull();
  });

  it('compares budget validity by calendar date when the API returns timestamps', () => {
    api.listMaster.mockImplementation((store: string) =>
      of(
        store === 'tiposComida'
          ? [{ id: 1, codigo: 'DESAYUNO' }]
          : [
              {
                id: 1,
                operacionId: 1,
                tipoComidaId: 1,
                monto: 5,
                vigenteDesde: '2026-11-03T00:00:00',
                vigenteHasta: '2026-12-04T00:00:00',
              },
            ],
      ),
    );
    service.load('presupuestos').subscribe();

    expect(service.presupuestoVigente(1, 'DESAYUNO', '2026-11-02')).toBeNull();
    expect(service.presupuestoVigente(1, 'DESAYUNO', '2026-11-03')).toBe(5);
    expect(service.presupuestoVigente(1, 'DESAYUNO', '2026-12-04')).toBe(5);
    expect(service.presupuestoVigente(1, 'DESAYUNO', '2026-12-05')).toBeNull();
  });

  it('finds the meal type by name when codes are numeric', () => {
    api.listMaster.mockImplementation((store: string) =>
      of(
        store === 'tiposComida'
          ? [{ id: 1, codigo: '001', nombre: 'DESAYUNO' }]
          : [{ id: 1, operacionId: 1, tipoComidaId: 1, monto: 5, vigenteDesde: '2026-11-03T00:00:00Z', vigenteHasta: '' }],
      ),
    );
    service.load('tiposComida').subscribe();
    service.load('presupuestos').subscribe();
    expect(service.presupuestoVigente(1, 'DESAYUNO', '2026-11-03')).toBe(5);
  });

  it('keeps loading the other catalogs when one request fails', () => {
    api.listMaster.mockImplementation((store: string) =>
      store === 'productos'
        ? throwError(() => new Error('boom'))
        : of(
            store === 'tiposComida'
              ? [{ id: 1, codigo: 'DESAYUNO' }]
              : [{ id: 1, operacionId: 1, tipoComidaId: 1, monto: 5, vigenteDesde: '2023-01-01', vigenteHasta: '' }],
          ),
    );
    let failure: unknown;
    service.loadAll().subscribe({ error: (error: unknown) => (failure = error) });

    expect((failure as Error).message).toBe('boom');
    expect(service.presupuestoVigente(1, 'DESAYUNO', '2026-11-03')).toBe(5);
  });

  it('maps warehouse fields and nullable request values to the OpenAPI contract', () => {
    service.create('almacenes', { nombre: 'Principal', sunat: '0001' }).subscribe();
    expect(api.createMaster).toHaveBeenCalledWith('almacenes', {
      nombre: 'Principal',
      codigoSunat: '0001',
    });

    service.create('categorias', { nombre: 'Oficina', descripcion: '' }).subscribe();
    expect(api.createMaster).toHaveBeenLastCalledWith('categorias', {
      nombre: 'Oficina',
      descripcion: null,
    });
  });

  it('searches products on the backend and merges new matches into the productos store', () => {
    api.listMaster.mockImplementation((_store: string, query?: Record<string, unknown>) =>
      _store === 'productos' && query?.['search'] === 'agua'
        ? of({ items: [{ id: 3234, codigo: '001020100001', nombre: 'Agua San Mateo', precio: 2.2 }] })
        : of({ items: [{ id: 1, codigo: '000001', nombre: 'Arroz', precio: 4.0 }] }),
    );

    service.load('productos').subscribe();
    expect(service.list('productos')().length).toBe(1);

    service.searchProducts('agua').subscribe();

    expect(api.listMaster).toHaveBeenLastCalledWith('productos', {
      page: 1,
      pageSize: 100,
      search: 'agua',
    });
    expect(service.list('productos')().map((p) => p['id'])).toEqual([1, 3234]);
  });
});

describe('apiRecords', () => {
  it('reads a result envelope with PascalCase warehouse fields', () => {
    expect(apiRecords({ result: { rows: [{ Id: 8, Nombre: 'Central', CodigoSunat: '0008' }] } }, 'almacenes')).toEqual([
      { id: 8, nombre: 'Central', codigoSunat: '0008', sunat: '0008' },
    ]);
  });

  it('rejects a response without a recognizable list', () => {
    expect(() => apiRecords({ message: 'ok' }, 'almacenes')).toThrow('no contiene una lista reconocible');
  });
});
