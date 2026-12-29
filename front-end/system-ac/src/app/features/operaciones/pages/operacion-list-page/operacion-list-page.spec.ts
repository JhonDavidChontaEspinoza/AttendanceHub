import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { describe, expect, it, vi } from 'vitest';
import { NavItem } from '../../../../layout/nav-items';
import { NavService } from '../../../../layout/nav.service';
import { OperacionHttpRepository } from '../../data-access/operacion-http.repository';
import { OperacionListPage } from './operacion-list-page';

describe('OperacionListPage', () => {
  it('renderiza la tabla de operaciones y botón de creación', () => {
    const repoMock = {
      getAll: vi.fn(() =>
        of([{ id: 1, codigo: 'OPE-001', nombre: 'Campamento Minero Sur', activo: true }])
      ),
    };

    const navMock = {
      items: signal<NavItem[]>([
        {
          label: 'Operaciones',
          route: '/maestros/operaciones',
          actions: ['nuevo', 'editar', 'eliminar'],
        },
      ]),
    };

    TestBed.configureTestingModule({
      imports: [OperacionListPage],
      providers: [
        { provide: OperacionHttpRepository, useValue: repoMock },
        { provide: NavService, useValue: navMock },
      ],
    });

    const fixture = TestBed.createComponent(OperacionListPage);
    fixture.detectChanges();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('Mantenimiento de operaciones');
    expect(text).toContain('Campamento Minero Sur');
    expect(text).toContain('OPE-001');
  });
});
