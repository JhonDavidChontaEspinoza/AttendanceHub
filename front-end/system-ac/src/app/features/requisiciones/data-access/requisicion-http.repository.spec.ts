import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import { RequisicionHttpRepository } from './requisicion-http.repository';

describe('RequisicionHttpRepository', () => {
  let repository: RequisicionHttpRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    repository = TestBed.inject(RequisicionHttpRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('consulta requisiciones paginadas y ejecuta cambios de estado', () => {
    repository.list({ estado: 1, page: 1, pageSize: 20 }).subscribe();
    const listReq = http.expectOne(`${SYSTEM_API_BASE_URL}/requisiciones?estado=1&page=1&pageSize=20`);
    expect(listReq.request.method).toBe('GET');
    listReq.flush([]);

    repository.changeStatus(15, 'aprobar').subscribe();
    const actionReq = http.expectOne(`${SYSTEM_API_BASE_URL}/requisiciones/15/aprobar`);
    expect(actionReq.request.method).toBe('POST');
    actionReq.flush({});
  });
});
