import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { afterEach, beforeEach, describe, expect, it } from 'vitest';
import { SYSTEM_API_BASE_URL } from '../../../core/api.config';
import { TipoComidaHttpRepository } from './tipo-comida-http.repository';

describe('TipoComidaHttpRepository', () => {
  let repository: TipoComidaHttpRepository;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    repository = TestBed.inject(TipoComidaHttpRepository);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('obtiene la lista de tipos de comida desde /api/v1/tipos-comida', () => {
    let result: unknown;
    repository.getAll().subscribe((items) => (result = items));

    const req = http.expectOne(`${SYSTEM_API_BASE_URL}/tipos-comida`);
    expect(req.request.method).toBe('GET');
    req.flush({
      items: [{ id: 1, codigo: 'DESAYUNO', nombre: 'Desayuno' }],
    });

    expect(result).toEqual([{ id: 1, codigo: 'DESAYUNO', nombre: 'Desayuno' }]);
  });
});
