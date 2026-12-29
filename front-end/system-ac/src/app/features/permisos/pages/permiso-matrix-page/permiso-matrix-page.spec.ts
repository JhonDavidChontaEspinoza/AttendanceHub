import { TestBed } from '@angular/core/testing';
import {
  LucideChevronDown,
  LucideChevronRight,
  LucideSave,
  LucideShield,
  provideLucideIcons,
} from '@lucide/angular';
import { of } from 'rxjs';
import { PermisoHttpRepository } from '../../data-access/permiso-http.repository';
import { PermissionTreeNode } from '../../models/permiso.model';
import { PermisoMatrixPage } from './permiso-matrix-page';

describe('PermisoMatrixPage', () => {
  const rolesMock = [{ id: 'r1', keyName: 'Employee', name: 'Empleado' }];
  const treeMock: PermissionTreeNode[] = [
    {
      id: 3001,
      title: 'Dashboard',
      icon: 'layout-dashboard',
      controlType: 'menu-left',
      parentId: null,
      order: 1,
      children: [],
    },
    {
      id: 3050,
      title: 'Administración',
      icon: 'users',
      controlType: 'menu-left',
      parentId: null,
      order: 2,
      children: [
        {
          id: 3051,
          title: 'Usuarios',
          icon: null,
          controlType: 'menu-left',
          parentId: 3050,
          order: 1,
          children: [],
        },
        {
          id: 3052,
          title: 'Roles',
          icon: null,
          controlType: 'menu-left',
          parentId: 3050,
          order: 2,
          children: [],
        },
        {
          id: 3053,
          title: 'Permisos',
          icon: null,
          controlType: 'menu-left',
          parentId: 3050,
          order: 3,
          children: [],
        },
      ],
    },
  ];

  const repoMock = {
    getRolesByTenant: () => of(rolesMock),
    getAllPermissions: () => of(treeMock),
    getPermissionsByRole: () =>
      of([
        treeMock[0],
        {
          ...treeMock[1],
          children: [treeMock[1].children[0], treeMock[1].children[2]],
        },
      ]),
    updateRolePermissions: vi.fn().mockReturnValue(of(true)),
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        { provide: PermisoHttpRepository, useValue: repoMock },
        provideLucideIcons(LucideShield, LucideSave, LucideChevronDown, LucideChevronRight),
      ],
    });
  });

  it('starts with unselected role combo showing "Sin Rol Seleccionado" and loads permissions when a role is picked', () => {
    const fixture = TestBed.createComponent(PermisoMatrixPage);
    fixture.detectChanges();
    const el: HTMLElement = fixture.nativeElement;

    expect(el.querySelector('h1')?.textContent).toContain('Administración de permisos');
    expect(el.textContent).toContain('Sin Rol Seleccionado');

    // Select role via facade method
    (fixture.componentInstance as unknown as { onRoleChange(id: string | null): void }).onRoleChange('r1');
    fixture.detectChanges();

    expect(el.textContent).toContain('Hojas Seleccionadas: 3');
    expect(el.textContent).toContain('2/3');
    expect(el.textContent).toContain('Administración');
  });
});
