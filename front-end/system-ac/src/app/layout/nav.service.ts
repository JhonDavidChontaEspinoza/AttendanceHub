import { Injectable, computed, inject } from '@angular/core';
import { AuthPermission, AuthService } from '../core/auth.service';
import { NavAction, NavItem } from './nav-items';

const DEFAULT_ROUTE_ACTIONS: Record<string, NavAction[]> = {
  '/maestros/presupuestos-racion': ['nuevo', 'editar'],
};

@Injectable({ providedIn: 'root' })
export class NavService {
  private readonly auth = inject(AuthService);

  readonly items = computed<NavItem[]>(() =>
    this.mapPermissionsToNavItems(this.auth.permissions()),
  );

  private mapPermissionsToNavItems(permissions: readonly AuthPermission[]): NavItem[] {
    return [...permissions]
      .filter((perm) => perm.controlType?.toLowerCase() === 'menu-left')
      .sort((a, b) => (a.order ?? 0) - (b.order ?? 0))
      .map((perm) => {
        const menuChildren = this.mapPermissionsToNavItems(perm.children ?? []);
        const route = perm.path && perm.path !== '#' ? perm.path : undefined;

        const item: NavItem = {
          label: perm.keyName,
          ...(perm.icon ? { icon: perm.icon } : {}),
          ...(route ? { route, actions: DEFAULT_ROUTE_ACTIONS[route] ?? ['nuevo', 'editar', 'eliminar'] } : {}),
          ...(menuChildren.length > 0 ? { children: menuChildren } : {}),
        };

        return item;
      });
  }
}
