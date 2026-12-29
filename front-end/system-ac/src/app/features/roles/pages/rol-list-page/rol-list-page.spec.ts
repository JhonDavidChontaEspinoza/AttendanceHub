import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import {
  LucideKeyRound,
  LucideLanguages,
  LucidePlus,
  LucideShield,
  LucideX,
  provideLucideIcons,
} from '@lucide/angular';
import { of } from 'rxjs';
import { NavItem } from '../../../../layout/nav-items';
import { NavService } from '../../../../layout/nav.service';
import { RolHttpRepository } from '../../data-access/rol-http.repository';
import { RolListPage } from './rol-list-page';

describe('RolListPage', () => {
  const rolesMock = [{ id: 'r1', keyName: 'Employee', name: 'Empleado' }];

  const repoMock = {
    getAllByTenant: () => of(rolesMock),
    getById: vi.fn(),
    create: vi.fn(),
    update: vi.fn(),
    delete: vi.fn(),
  };

  const navMock = {
    items: signal<NavItem[]>([
      {
        label: 'Roles',
        route: '/administracion/roles',
        actions: ['nuevo', 'editar', 'eliminar'],
      },
    ]),
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        { provide: RolHttpRepository, useValue: repoMock },
        { provide: NavService, useValue: navMock },
        provideLucideIcons(
          LucideShield,
          LucidePlus,
          LucideKeyRound,
          LucideLanguages,
          LucideX
        ),
      ],
    });
  });

  it('renders roles table and opens the create role modal', () => {
    const fixture = TestBed.createComponent(RolListPage);
    fixture.detectChanges();
    const el: HTMLElement = fixture.nativeElement;

    expect(el.querySelector('h1')?.textContent).toContain('Mantenimiento de roles');
    expect(el.textContent).toContain('Employee');
    expect(el.textContent).toContain('Empleado');

    const newBtn = Array.from(el.querySelectorAll('button')).find((b) =>
      b.textContent?.includes('Nuevo rol')
    );
    newBtn?.click();
    fixture.detectChanges();

    expect(el.querySelector('#rol-modal-title')?.textContent).toContain('Nuevo rol');
  });
});
