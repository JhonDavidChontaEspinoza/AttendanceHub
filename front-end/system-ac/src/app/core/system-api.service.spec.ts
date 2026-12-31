import { HttpErrorResponse, provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { SYSTEM_API_BASE_URL } from './api.config';
import { SystemApiService, apiErrorMessage } from './system-api.service';

describe('SystemApiService', () => {
  let api: SystemApiService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    api = TestBed.inject(SystemApiService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('uses the OpenAPI v1 route and pagination for master lists', () => {
    api.listMaster('unidadesMedida').subscribe();
    const request = http.expectOne(`${SYSTEM_API_BASE_URL}/unidades-medida?page=1&pageSize=100`);
    expect(request.request.method).toBe('GET');
    request.flush([]);
  });

  it('sends master mutations to their resource endpoint', () => {
    api.createMaster('unidadesMedida', { codigoSunat: 'KGM', codigoComercial: 'KG', nombre: 'Kilogramo' }).subscribe();
    const request = http.expectOne(`${SYSTEM_API_BASE_URL}/unidades-medida`);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ codigoSunat: 'KGM', codigoComercial: 'KG', nombre: 'Kilogramo' });
    request.flush({});
  });

  it('passes requisition filters and status actions to the documented routes', () => {
    api.listRequisitions({ estado: 1, page: 2, pageSize: 20 }).subscribe();
    const list = http.expectOne(`${SYSTEM_API_BASE_URL}/requisiciones?estado=1&page=2&pageSize=20`);
    expect(list.request.method).toBe('GET');
    list.flush([]);

    api.changeRequisitionStatus(42, 'aprobar').subscribe();
    const action = http.expectOne(`${SYSTEM_API_BASE_URL}/requisiciones/42/aprobar`);
    expect(action.request.method).toBe('POST');
    action.flush({});
  });

  it('calls consultas dni and ruc endpoints', () => {
    api.consultarDni('70894512').subscribe();
    const dniReq = http.expectOne(`${SYSTEM_API_BASE_URL}/consultas/dni/70894512`);
    expect(dniReq.request.method).toBe('GET');
    dniReq.flush({});

    api.consultarRuc('20601138572').subscribe();
    const rucReq = http.expectOne(`${SYSTEM_API_BASE_URL}/consultas/ruc/20601138572`);
    expect(rucReq.request.method).toBe('GET');
    rucReq.flush({});
  });

  it('extracts ProblemDetails title, detail, validation errors, and string bodies in apiErrorMessage', () => {
    const problemTitle = new HttpErrorResponse({
      status: 400,
      error: {
        type: 'https://tools.ietf.org/html/rfc9110#section-15.5.1',
        title: 'Ya existe una requisición ordinaria para operación, fecha y comida.',
        status: 400,
        errors: {},
      },
    });
    expect(apiErrorMessage(problemTitle)).toBe(
      'Ya existe una requisición ordinaria para operación, fecha y comida.',
    );

    const validationProblem = new HttpErrorResponse({
      status: 400,
      error: {
        title: 'One or more validation errors occurred.',
        errors: { Codigo: ['El código es requerido.'] },
      },
    });
    expect(apiErrorMessage(validationProblem)).toBe('El código es requerido.');

    const problemDetail = new HttpErrorResponse({
      status: 400,
      error: {
        title: 'Bad Request',
        detail: 'Detalle específico del error.',
      },
    });
    expect(apiErrorMessage(problemDetail)).toBe('Detalle específico del error.');

    const stringBody = new HttpErrorResponse({
      status: 400,
      error: 'Error en texto plano.',
    });
    expect(apiErrorMessage(stringBody)).toBe('Error en texto plano.');
  });
});
