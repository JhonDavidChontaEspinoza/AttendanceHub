import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { describe, expect, it, vi } from 'vitest';
import { NavItem } from '../../../../layout/nav-items';
import { NavService } from '../../../../layout/nav.service';
import { ProductoHttpRepository } from '../../data-access/producto-http.repository';
import { ProductoListPage } from './producto-list-page';

describe('ProductoListPage', () => {
  it('renderiza la tabla de productos y el botón de importar Kardex cuando está disponible', () => {
    const repoMock = {
      getAll: vi.fn(() =>
        of([
          {
            id: 1,
            codigo: '001020100000',
            nombre: 'KION',
            precio: 9,
            unidadMedidaId: 1,
            unidadMedida: 'Kg',
            categoriaId: 1,
            categoria: 'Verduras',
          },
        ])
      ),
      getUnidadesMedida: vi.fn(() =>
        of([{ id: 1, codigoSunat: 'KGM', codigoComercial: 'Kg', nombre: 'Kilogramo' }])
      ),
      getCategorias: vi.fn(() => of([{ id: 1, nombre: 'Verduras' }])),
      checkImportAvailability: vi.fn(() =>
        of({ puedeImportar: true, totalProductos: 0, totalMovimientos: 0 })
      ),
    };

    const navMock = {
      items: signal<NavItem[]>([
        {
          label: 'Productos',
          route: '/inventario/productos',
          actions: ['nuevo', 'editar', 'eliminar'],
        },
      ]),
    };

    TestBed.configureTestingModule({
      imports: [ProductoListPage],
      providers: [
        { provide: ProductoHttpRepository, useValue: repoMock },
        { provide: NavService, useValue: navMock },
      ],
    });

    const fixture = TestBed.createComponent(ProductoListPage);
    fixture.detectChanges();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('Mantenimiento de productos');
    expect(text).toContain('KION');
    expect(text).toContain('Importar Kardex Valorizado');
    expect(text).toContain('Nuevo producto');
  });
});
