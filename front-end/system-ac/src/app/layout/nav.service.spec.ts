import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { AuthPermission, AuthService } from '../core/auth.service';
import { NavService } from './nav.service';

const mockPermissions: AuthPermission[] = [
  {
    permissionId: 3008,
    keyName: 'Masters',
    icon: 'database',
    controlType: 'menu-left',
    path: '#',
    parentId: null,
    order: 3,
    children: [
      {
        permissionId: 3013,
        keyName: 'Budget per Serving',
        icon: 'coins',
        controlType: 'menu-left',
        path: '/maestros/presupuestos-racion',
        parentId: 3008,
        order: 5,
        children: [
          {
            permissionId: 3031,
            keyName: 'inventory_permissions.portion_budgets.create',
            icon: null,
            controlType: 'action',
            path: '#',
            parentId: 3013,
            order: 1,
            children: [],
          },
        ],
      },
    ],
  },
  {
    permissionId: 3001,
    keyName: 'Dashboard',
    icon: 'layout-dashboard',
    controlType: 'menu-left',
    path: '/dashboard',
    parentId: null,
    order: 1,
    children: [],
  },
  {
    permissionId: 3002,
    keyName: 'Inventory',
    icon: 'boxes',
    controlType: 'menu-left',
    path: '#',
    parentId: null,
    order: 2,
    children: [
      {
        permissionId: 3003,
        keyName: 'Warehouses',
        icon: 'warehouse',
        controlType: 'menu-left',
        path: '/inventario/almacenes',
        parentId: 3002,
        order: 1,
        children: [
          {
            permissionId: 3015,
            keyName: 'inventory_permissions.warehouses.create',
            icon: null,
            controlType: 'action',
            path: '#',
            parentId: 3003,
            order: 1,
            children: [],
          },
          {
            permissionId: 3016,
            keyName: 'inventory_permissions.warehouses.edit',
            icon: null,
            controlType: 'action',
            path: '#',
            parentId: 3003,
            order: 2,
            children: [],
          },
        ],
      },
    ],
  },
];

describe('NavService', () => {
  const permissionsSignal = signal<AuthPermission[]>(mockPermissions);

  beforeEach(() => {
    permissionsSignal.set(mockPermissions);
    TestBed.configureTestingModule({
      providers: [
        NavService,
        {
          provide: AuthService,
          useValue: {
            permissions: permissionsSignal.asReadonly(),
          },
        },
      ],
    });
  });

  it('builds menu items ordered by "order" and filtered by controlType "menu-left"', () => {
    const nav = TestBed.inject(NavService);
    const items = nav.items();

    expect(items.map((i) => i.label)).toEqual(['Dashboard', 'Inventory', 'Masters']);

    const dashboard = items[0];
    expect(dashboard.route).toBe('/dashboard');
    expect(dashboard.icon).toBe('layout-dashboard');
    expect(dashboard.children).toBeUndefined();

    const inventory = items[1];
    expect(inventory.route).toBeUndefined();
    expect(inventory.icon).toBe('boxes');
    expect(inventory.children?.length).toBe(1);

    const warehouses = inventory.children![0];
    expect(warehouses.label).toBe('Warehouses');
    expect(warehouses.route).toBe('/inventario/almacenes');
    expect(warehouses.icon).toBe('warehouse');
    expect(warehouses.children).toBeUndefined();
  });

  it('updates reactively when session permissions change', () => {
    const nav = TestBed.inject(NavService);
    expect(nav.items().length).toBe(3);

    permissionsSignal.set([]);
    expect(nav.items()).toEqual([]);
  });
});
