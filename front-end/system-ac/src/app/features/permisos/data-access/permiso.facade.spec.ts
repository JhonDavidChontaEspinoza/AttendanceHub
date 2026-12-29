import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { PermissionTreeNode } from '../models/permiso.model';
import { PermisoHttpRepository } from './permiso-http.repository';
import { PermisoFacade } from './permiso.facade';

const masterTree: PermissionTreeNode[] = [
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
        children: [
          {
            id: 3901,
            title: 'users.create',
            icon: null,
            controlType: 'action',
            parentId: 3051,
            order: 1,
            children: [],
          },
        ],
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

describe('PermisoFacade', () => {
  const repoMock = {
    getRolesByTenant: vi.fn(),
    getAllPermissions: vi.fn(),
    getPermissionsByRole: vi.fn(),
    updateRolePermissions: vi.fn(),
  };

  beforeEach(() => {
    vi.clearAllMocks();
    TestBed.configureTestingModule({
      providers: [
        PermisoFacade,
        { provide: PermisoHttpRepository, useValue: repoMock },
      ],
    });
  });

  it('loads roles without preselecting any role', () => {
    const roles = [{ id: 'r1', keyName: 'Employee', name: 'Empleado' }];
    repoMock.getRolesByTenant.mockReturnValue(of(roles));

    const facade = TestBed.inject(PermisoFacade);
    facade.loadRoles();

    expect(facade.roles()).toEqual(roles);
    expect(facade.selectedRoleId()).toBeNull();
    expect(repoMock.getAllPermissions).not.toHaveBeenCalled();
  });

  it('loads master tree (excluding action nodes from visible tree) and selects assigned leaves on role pick', () => {
    repoMock.getAllPermissions.mockReturnValue(of(masterTree));
    repoMock.getPermissionsByRole.mockReturnValue(
      of([
        masterTree[0],
        {
          ...masterTree[1],
          children: [masterTree[1].children[0], masterTree[1].children[2]],
        },
      ])
    );

    const facade = TestBed.inject(PermisoFacade);
    facade.selectRole('r1');

    expect(facade.menuTree().length).toBe(2);
    // Usuarios node should NOT have 'action' child in visible tree
    expect(facade.menuTree()[1].children[0].children.length).toBe(0);
    // Selected leaves: Dashboard (3001), Usuarios (3051), Permisos (3053)
    expect(facade.selectedLeafCount()).toBe(3);
    expect(facade.hasChanges()).toBe(false);
  });

  it('toggles group and includes parent menu IDs when saving partial selections', () => {
    repoMock.getAllPermissions.mockReturnValue(of(masterTree));
    repoMock.getPermissionsByRole.mockReturnValue(
      of([
        masterTree[0],
        {
          ...masterTree[1],
          children: [masterTree[1].children[0]],
        },
      ])
    );
    repoMock.updateRolePermissions.mockReturnValue(of(true));

    const facade = TestBed.inject(PermisoFacade);
    facade.selectRole('r1');

    // Toggle Permisos (3053) on -> partial Administración (3051, 3053 selected; 3052 unselected)
    facade.toggleNode(facade.menuTree()[1].children[2]);
    expect(facade.selectedLeafCount()).toBe(3);
    expect(facade.hasChanges()).toBe(true);

    facade.save();
    expect(repoMock.updateRolePermissions).toHaveBeenCalledTimes(1);
    const payload = repoMock.updateRolePermissions.mock.calls[0][0];
    expect(payload.roleId).toBe('r1');
    // Includes 3001 (Dashboard), 3051 (Usuarios), 3901 (preserved action under 3051), 3053 (Permisos), and parent 3050 (Administración)
    expect(new Set(payload.permissionIds)).toEqual(new Set([3001, 3051, 3901, 3053, 3050]));
  });

  it('reverts unsaved changes back to initial role snapshot', () => {
    repoMock.getAllPermissions.mockReturnValue(of(masterTree));
    repoMock.getPermissionsByRole.mockReturnValue(of([masterTree[0]]));

    const facade = TestBed.inject(PermisoFacade);
    facade.selectRole('r1');
    expect(facade.selectedLeafCount()).toBe(1);

    facade.toggleNode(facade.menuTree()[1]); // Select all 3 leaves under Administración
    expect(facade.selectedLeafCount()).toBe(4);
    expect(facade.hasChanges()).toBe(true);

    facade.revertChanges();
    expect(facade.selectedLeafCount()).toBe(1);
    expect(facade.hasChanges()).toBe(false);
  });
});
