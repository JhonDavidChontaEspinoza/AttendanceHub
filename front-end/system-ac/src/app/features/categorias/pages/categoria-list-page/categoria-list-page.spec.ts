import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { describe, expect, it, vi } from 'vitest';
import { NavItem } from '../../../../layout/nav-items';
import { NavService } from '../../../../layout/nav.service';
import { CategoriaHttpRepository } from '../../data-access/categoria-http.repository';
import { CategoriaListPage } from './categoria-list-page';

describe('CategoriaListPage', () => {
  it('renderiza la tabla de categorías y botón de creación', () => {
    const repoMock = {
      getAll: vi.fn(() =>
        of([{ id: 1, nombre: 'Verduras', descripcion: 'Hortalizas', activo: true }])
      ),
    };

    const navMock = {
      items: signal<NavItem[]>([
        {
          label: 'Categorías',
          route: '/inventario/categorias',
          actions: ['nuevo', 'editar', 'eliminar'],
        },
      ]),
    };

    TestBed.configureTestingModule({
      imports: [CategoriaListPage],
      providers: [
        { provide: CategoriaHttpRepository, useValue: repoMock },
        { provide: NavService, useValue: navMock },
      ],
    });

    const fixture = TestBed.createComponent(CategoriaListPage);
    fixture.detectChanges();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('Mantenimiento de categorías');
    expect(text).toContain('Verduras');
    expect(text).toContain('Hortalizas');
    expect(text).toContain('Nuevo categoría');
  });
});
