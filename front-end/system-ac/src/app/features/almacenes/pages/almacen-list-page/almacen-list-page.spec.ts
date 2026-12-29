import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { describe, expect, it, vi } from 'vitest';
import { NavItem } from '../../../../layout/nav-items';
import { NavService } from '../../../../layout/nav.service';
import { AlmacenHttpRepository } from '../../data-access/almacen-http.repository';
import { AlmacenListPage } from './almacen-list-page';

describe('AlmacenListPage', () => {
  it('renderiza la tabla de almacenes y botón de creación', () => {
    const repoMock = {
      getAll: vi.fn(() =>
        of([{ id: 1, nombre: 'Principal', codigoSunat: '0001', activo: true }])
      ),
    };

    const navMock = {
      items: signal<NavItem[]>([
        {
          label: 'Almacenes',
          route: '/inventario/almacenes',
          actions: ['nuevo', 'editar', 'eliminar'],
        },
      ]),
    };

    TestBed.configureTestingModule({
      imports: [AlmacenListPage],
      providers: [
        { provide: AlmacenHttpRepository, useValue: repoMock },
        { provide: NavService, useValue: navMock },
      ],
    });

    const fixture = TestBed.createComponent(AlmacenListPage);
    fixture.detectChanges();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('Mantenimiento de almacenes');
    expect(text).toContain('Principal');
    expect(text).toContain('0001');
    expect(text).toContain('Nuevo almacén');
  });
});
