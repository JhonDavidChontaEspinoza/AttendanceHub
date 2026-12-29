import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import {
  LucideEye,
  LucideEyeOff,
  LucideLock,
  LucideMail,
  LucidePlus,
  LucideShield,
  LucideUser,
  LucideUsers,
  LucideX,
  provideLucideIcons,
} from '@lucide/angular';
import { of } from 'rxjs';
import { NavItem } from '../../../../layout/nav-items';
import { NavService } from '../../../../layout/nav.service';
import { UsuarioHttpRepository } from '../../data-access/usuario-http.repository';
import { UsuarioListPage } from './usuario-list-page';

describe('UsuarioListPage', () => {
  const usuariosMock = [
    {
      id: 'u1',
      userName: 'pgonzales',
      email: 'jhon_david_chonta@hotmail.com',
      roles: ['Employee'],
    },
  ];
  const rolesMock = [{ id: 'r1', keyName: 'Employee', name: 'Empleado' }];

  const repoMock = {
    getAll: () => of(usuariosMock),
    getById: vi.fn(),
    create: vi.fn(),
    update: vi.fn(),
    delete: vi.fn(),
    getRolesByTenant: () => of(rolesMock),
  };

  const navMock = {
    items: signal<NavItem[]>([
      {
        label: 'Users',
        route: '/administracion/usuarios',
        actions: ['nuevo', 'editar', 'eliminar'],
      },
    ]),
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        { provide: UsuarioHttpRepository, useValue: repoMock },
        { provide: NavService, useValue: navMock },
        provideLucideIcons(
          LucideUsers,
          LucidePlus,
          LucideUser,
          LucideMail,
          LucideLock,
          LucideEye,
          LucideEyeOff,
          LucideShield,
          LucideX
        ),
      ],
    });
  });

  it('renders users table and opens the create user modal with tenant roles', () => {
    const fixture = TestBed.createComponent(UsuarioListPage);
    fixture.detectChanges();
    const el: HTMLElement = fixture.nativeElement;

    expect(el.querySelector('h1')?.textContent).toContain('Mantenimiento de usuarios');
    expect(el.textContent).toContain('pgonzales');
    expect(el.textContent).toContain('jhon_david_chonta@hotmail.com');
    expect(el.textContent).toContain('Employee');

    const newBtn = Array.from(el.querySelectorAll('button')).find((b) =>
      b.textContent?.includes('Nuevo usuario')
    );
    newBtn?.click();
    fixture.detectChanges();

    expect(el.querySelector('#usuario-modal-title')?.textContent).toContain('Nuevo usuario');
    expect(el.textContent).toContain('Empleado');
  });
});
