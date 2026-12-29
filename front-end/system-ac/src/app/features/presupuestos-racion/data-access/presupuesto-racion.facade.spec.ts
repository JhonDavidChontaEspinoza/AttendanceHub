import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { beforeEach, describe, expect, it, vi } from 'vitest';
import { PresupuestoRacion } from '../models/presupuesto-racion.model';
import { PresupuestoRacionHttpRepository } from './presupuesto-racion-http.repository';
import { PresupuestoRacionFacade } from './presupuesto-racion.facade';

describe('PresupuestoRacionFacade', () => {
  const mockPresupuestos: PresupuestoRacion[] = [
    {
      id: 1,
      operacionId: 1,
      tipoComidaId: 1,
      monto: 5,
      vigenteDesde: '2023-01-01',
      vigenteHasta: '2023-12-31',
    },
  ];

  const repositoryMock = {
    getAll: vi.fn(() => of(mockPresupuestos)),
    getOperaciones: vi.fn(() =>
      of([{ id: 1, codigo: 'OPE-001', nombre: 'Campamento Sur', activo: true }])
    ),
    getTiposComida: vi.fn(() => of([{ id: 1, codigo: 'DESAYUNO', nombre: 'Desayuno' }])),
    create: vi.fn(() => of(mockPresupuestos[0])),
    update: vi.fn(() => of(mockPresupuestos[0])),
    delete: vi.fn(() => of(void 0)),
  };

  let facade: PresupuestoRacionFacade;

  beforeEach(() => {
    vi.clearAllMocks();
    TestBed.configureTestingModule({
      providers: [
        PresupuestoRacionFacade,
        { provide: PresupuestoRacionHttpRepository, useValue: repositoryMock },
      ],
    });
    facade = TestBed.inject(PresupuestoRacionFacade);
  });

  it('carga presupuestos y catálogos y enriquece las etiquetas', () => {
    facade.loadInitialData();

    expect(facade.presupuestosEnriquecidos()[0]).toMatchObject({
      operacion: 'OPE-001 - Campamento Sur',
      tipoComida: 'Desayuno',
    });
  });

  it('valida solapamiento de rangos de vigencia y montos no positivos', () => {
    facade.loadInitialData();
    const onSuccess = vi.fn();

    facade.save(
      {
        operacionId: 1,
        tipoComidaId: 1,
        monto: 6,
        vigenteDesde: '2023-06-01',
        vigenteHasta: '2024-01-01',
      },
      null,
      onSuccess
    );
    expect(facade.formError()).toContain('solapa');

    facade.save(
      {
        operacionId: 1,
        tipoComidaId: 1,
        monto: 0,
        vigenteDesde: '2024-01-01',
        vigenteHasta: null,
      },
      null,
      onSuccess
    );
    expect(facade.formError()).toContain('mayor a 0');
    expect(repositoryMock.create).not.toHaveBeenCalled();
  });
});
