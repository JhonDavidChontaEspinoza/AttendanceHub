import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { describe, expect, it, vi } from 'vitest';
import { NavItem } from '../../../../layout/nav-items';
import { NavService } from '../../../../layout/nav.service';
import { UnidadMedidaHttpRepository } from '../../data-access/unidad-medida-http.repository';
import { UnidadMedidaListPage } from './unidad-medida-list-page';

describe('UnidadMedidaListPage', () => {
  it('renderiza la tabla de unidades de medida y botón de creación', () => {
    const repoMock = {
      getAll: vi.fn(() =>
        of([{ id: 1, codigoSunat: 'KGM', codigoComercial: 'KG', nombre: 'Kilogramo', activo: true }])
      ),
    };

    const navMock = {
      items: signal<NavItem[]>([
        {
          label: 'Unidades de medida',
          route: '/maestros/unidades-medida',
          actions: ['nuevo', 'editar', 'eliminar'],
        },
      ]),
    };

    TestBed.configureTestingModule({
      imports: [UnidadMedidaListPage],
      providers: [
        { provide: UnidadMedidaHttpRepository, useValue: repoMock },
        { provide: NavService, useValue: navMock },
      ],
    });

    const fixture = TestBed.createComponent(UnidadMedidaListPage);
    fixture.detectChanges();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('Mantenimiento de unidades de medida');
    expect(text).toContain('Kilogramo');
    expect(text).toContain('KGM');
  });
});
