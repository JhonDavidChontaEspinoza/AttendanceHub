import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { describe, expect, it, vi } from 'vitest';
import { NavItem } from '../../../../layout/nav-items';
import { NavService } from '../../../../layout/nav.service';
import { PresupuestoRacionHttpRepository } from '../../data-access/presupuesto-racion-http.repository';
import { PresupuestoRacionListPage } from './presupuesto-racion-list-page';

describe('PresupuestoRacionListPage', () => {
  it('renderiza la tabla de presupuestos por ración con fechas formateadas', () => {
    const repoMock = {
      getAll: vi.fn(() =>
        of([
          {
            id: 1,
            operacionId: 1,
            tipoComidaId: 1,
            monto: 5,
            vigenteDesde: '2026-11-01',
            vigenteHasta: null,
          },
        ])
      ),
      getOperaciones: vi.fn(() =>
        of([{ id: 1, codigo: 'OPE-001', nombre: 'Campamento Sur', activo: true }])
      ),
      getTiposComida: vi.fn(() => of([{ id: 1, codigo: 'DESAYUNO', nombre: 'Desayuno' }])),
    };

    const navMock = {
      items: signal<NavItem[]>([
        {
          label: 'Presupuestos',
          route: '/maestros/presupuestos-racion',
          actions: ['nuevo', 'editar'],
        },
      ]),
    };

    TestBed.configureTestingModule({
      imports: [PresupuestoRacionListPage],
      providers: [
        { provide: PresupuestoRacionHttpRepository, useValue: repoMock },
        { provide: NavService, useValue: navMock },
      ],
    });

    const fixture = TestBed.createComponent(PresupuestoRacionListPage);
    fixture.detectChanges();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('Presupuesto por ración');
    expect(text).toContain('OPE-001 - Campamento Sur');
    expect(text).toContain('Desayuno');
    expect(text).toContain('01/11/2026');
  });
});
