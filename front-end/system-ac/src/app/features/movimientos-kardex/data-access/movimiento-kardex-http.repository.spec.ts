import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import { MovimientoKardexHttpRepository } from './movimiento-kardex-http.repository';

describe('MovimientoKardexHttpRepository', () => {
  let repo: MovimientoKardexHttpRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting(), MovimientoKardexHttpRepository],
    });
    repo = TestBed.inject(MovimientoKardexHttpRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('posts inventory movements to the documented endpoints', () => {
    repo.registerEntry({ almacenId: 1 }).subscribe();
    const entryReq = http.expectOne(`${SYSTEM_API_BASE_URL}/movimientos/entradas`);
    expect(entryReq.request.method).toBe('POST');
    entryReq.flush({});

    repo.registerAdjustment({ almacenId: 1, esEntrada: true }).subscribe();
    const adjReq = http.expectOne(`${SYSTEM_API_BASE_URL}/movimientos/ajustes`);
    expect(adjReq.request.method).toBe('POST');
    adjReq.flush({});

    repo.registerTransfer({ almacenOrigenId: 1, almacenDestinoId: 2 }).subscribe();
    const trfReq = http.expectOne(`${SYSTEM_API_BASE_URL}/movimientos/transferencias`);
    expect(trfReq.request.method).toBe('POST');
    trfReq.flush({});
  });

  it('queries kardex and closes accounting periods', () => {
    repo.getKardex('fisico', { almacenId: 1, page: 1, pageSize: 100 }).subscribe();
    const kardexReq = http.expectOne(`${SYSTEM_API_BASE_URL}/kardex/fisico?almacenId=1&page=1&pageSize=100`);
    expect(kardexReq.request.method).toBe('GET');
    kardexReq.flush({ items: [] });

    repo.closePeriod(2026, 11).subscribe();
    const closeReq = http.expectOne(`${SYSTEM_API_BASE_URL}/periodos/2026/11/cerrar`);
    expect(closeReq.request.method).toBe('POST');
    closeReq.flush({});
  });
});
