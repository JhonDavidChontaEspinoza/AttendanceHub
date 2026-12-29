import { Injectable, computed, inject, signal } from '@angular/core';
import { finalize, forkJoin, of } from 'rxjs';
import { apiErrorMessage } from '../../../core/system-api.service';
import { SelectOption } from '../../../shared';
import { PermissionTreeNode, RolOption } from '../models/permiso.model';
import { PermisoHttpRepository } from './permiso-http.repository';

interface TreeBuildResult {
  menuTree: PermissionTreeNode[];
  leafIds: Set<number>;
  hiddenActionsByMenuId: Map<number, number[]>;
}

function buildMenuTree(nodes: readonly PermissionTreeNode[]): TreeBuildResult {
  const leafIds = new Set<number>();
  const hiddenActionsByMenuId = new Map<number, number[]>();

  const collectActionIds = (items: readonly PermissionTreeNode[]): number[] => {
    const ids: number[] = [];
    for (const item of items) {
      if (item.controlType?.toLowerCase() === 'action') {
        ids.push(item.id);
      }
      if (item.children?.length) {
        ids.push(...collectActionIds(item.children));
      }
    }
    return ids;
  };

  const mapMenuNodes = (items: readonly PermissionTreeNode[]): PermissionTreeNode[] =>
    [...items]
      .filter((node) => node.controlType?.toLowerCase() === 'menu-left')
      .sort((a, b) => (a.order ?? 0) - (b.order ?? 0))
      .map((node) => {
        const rawChildren = node.children ?? [];
        const menuChildren = mapMenuNodes(rawChildren);
        const directActions = rawChildren
          .filter((child) => child.controlType?.toLowerCase() === 'action')
          .flatMap((child) => [child.id, ...collectActionIds(child.children ?? [])]);

        if (directActions.length > 0) {
          hiddenActionsByMenuId.set(node.id, directActions);
        }

        if (menuChildren.length === 0) {
          leafIds.add(node.id);
        }

        return {
          ...node,
          children: menuChildren,
        };
      });

  return {
    menuTree: mapMenuNodes(nodes),
    leafIds,
    hiddenActionsByMenuId,
  };
}

function collectNodeIds(nodes: readonly PermissionTreeNode[], filterControlType?: string): Set<number> {
  const ids = new Set<number>();
  const target = filterControlType?.toLowerCase();

  const walk = (items: readonly PermissionTreeNode[]) => {
    for (const item of items) {
      if (!target || item.controlType?.toLowerCase() === target) {
        ids.add(item.id);
      }
      if (item.children?.length) walk(item.children);
    }
  };

  walk(nodes);
  return ids;
}

export function collectDescendantLeafIds(node: PermissionTreeNode): number[] {
  if (!node.children.length) return [node.id];
  return node.children.flatMap((child) => collectDescendantLeafIds(child));
}

function collectSaveIds(
  nodes: readonly PermissionTreeNode[],
  selectedLeafIds: ReadonlySet<number>,
  assignedActionIds: ReadonlySet<number>,
  hiddenActionsByMenuId: ReadonlyMap<number, number[]>
): number[] {
  const ids = new Set<number>();

  const visit = (node: PermissionTreeNode): boolean => {
    if (node.children.length === 0) {
      const checked = selectedLeafIds.has(node.id);
      if (checked) {
        ids.add(node.id);
        for (const actionId of hiddenActionsByMenuId.get(node.id) ?? []) {
          if (assignedActionIds.has(actionId)) {
            ids.add(actionId);
          }
        }
      }
      return checked;
    }

    let anyChildSelected = false;
    for (const child of node.children) {
      if (visit(child)) {
        anyChildSelected = true;
      }
    }
    if (anyChildSelected) {
      ids.add(node.id);
      for (const actionId of hiddenActionsByMenuId.get(node.id) ?? []) {
        if (assignedActionIds.has(actionId)) {
          ids.add(actionId);
        }
      }
    }
    return anyChildSelected;
  };

  for (const root of nodes) {
    visit(root);
  }
  return [...ids];
}

function setsEqual(a: ReadonlySet<number>, b: ReadonlySet<number>): boolean {
  if (a.size !== b.size) return false;
  for (const item of a) {
    if (!b.has(item)) return false;
  }
  return true;
}

@Injectable()
export class PermisoFacade {
  private readonly repository = inject(PermisoHttpRepository);

  readonly #roles = signal<RolOption[]>([]);
  readonly #masterLoaded = signal(false);
  readonly #menuTree = signal<PermissionTreeNode[]>([]);
  readonly #leafIds = signal<ReadonlySet<number>>(new Set());
  readonly #hiddenActionsByMenuId = signal<ReadonlyMap<number, number[]>>(new Map());
  readonly #selectedRoleId = signal<string | null>(null);
  readonly #selectedLeafIds = signal<ReadonlySet<number>>(new Set());
  readonly #initialLeafIds = signal<ReadonlySet<number>>(new Set());
  readonly #assignedActionIds = signal<ReadonlySet<number>>(new Set());
  readonly #loadingRoles = signal(false);
  readonly #loadingPermissions = signal(false);
  readonly #saving = signal(false);
  readonly #pageError = signal<string | null>(null);
  readonly #saveSuccess = signal<string | null>(null);

  readonly roles = this.#roles.asReadonly();
  readonly menuTree = this.#menuTree.asReadonly();
  readonly selectedRoleId = this.#selectedRoleId.asReadonly();
  readonly selectedLeafIds = this.#selectedLeafIds.asReadonly();
  readonly loadingRoles = this.#loadingRoles.asReadonly();
  readonly loadingPermissions = this.#loadingPermissions.asReadonly();
  readonly saving = this.#saving.asReadonly();
  readonly pageError = this.#pageError.asReadonly();
  readonly saveSuccess = this.#saveSuccess.asReadonly();

  readonly roleOptions = computed<SelectOption<string>[]>(() =>
    this.#roles().map((role) => ({
      value: role.id,
      label: role.name || role.keyName,
    }))
  );

  readonly selectedLeafCount = computed(() => this.#selectedLeafIds().size);

  readonly hasChanges = computed(
    () =>
      this.#selectedRoleId() !== null &&
      !setsEqual(this.#selectedLeafIds(), this.#initialLeafIds())
  );

  loadRoles(): void {
    this.#loadingRoles.set(true);
    this.#pageError.set(null);

    this.repository
      .getRolesByTenant()
      .pipe(finalize(() => this.#loadingRoles.set(false)))
      .subscribe({
        next: (roles) => this.#roles.set(roles),
        error: (err: unknown) => this.#pageError.set(apiErrorMessage(err)),
      });
  }

  selectRole(roleId: string | null): void {
    this.#selectedRoleId.set(roleId);
    this.#pageError.set(null);
    this.#saveSuccess.set(null);

    if (!roleId) {
      this.#selectedLeafIds.set(new Set());
      this.#initialLeafIds.set(new Set());
      this.#assignedActionIds.set(new Set());
      return;
    }

    this.#loadingPermissions.set(true);

    const master$ = this.#masterLoaded()
      ? of<PermissionTreeNode[] | null>(null)
      : this.repository.getAllPermissions();

    forkJoin({
      master: master$,
      rolePermissions: this.repository.getPermissionsByRole(roleId),
    })
      .pipe(finalize(() => this.#loadingPermissions.set(false)))
      .subscribe({
        next: ({ master, rolePermissions }) => {
          if (master !== null) {
            const built = buildMenuTree(master);
            this.#menuTree.set(built.menuTree);
            this.#leafIds.set(built.leafIds);
            this.#hiddenActionsByMenuId.set(built.hiddenActionsByMenuId);
            this.#masterLoaded.set(true);
          }

          const allAssignedIds = collectNodeIds(rolePermissions);
          const selectedLeaves = new Set<number>();
          for (const leafId of this.#leafIds()) {
            if (allAssignedIds.has(leafId)) {
              selectedLeaves.add(leafId);
            }
          }

          this.#selectedLeafIds.set(selectedLeaves);
          this.#initialLeafIds.set(new Set(selectedLeaves));
          this.#assignedActionIds.set(collectNodeIds(rolePermissions, 'action'));
        },
        error: (err: unknown) => this.#pageError.set(apiErrorMessage(err)),
      });
  }

  toggleNode(node: PermissionTreeNode): void {
    this.#saveSuccess.set(null);
    const descendantLeaves = collectDescendantLeafIds(node);
    const current = this.#selectedLeafIds();
    const allSelected = descendantLeaves.every((id) => current.has(id));

    const next = new Set(current);
    if (allSelected) {
      for (const id of descendantLeaves) next.delete(id);
    } else {
      for (const id of descendantLeaves) next.add(id);
    }
    this.#selectedLeafIds.set(next);
  }

  revertChanges(): void {
    this.#saveSuccess.set(null);
    this.#selectedLeafIds.set(new Set(this.#initialLeafIds()));
  }

  save(): void {
    const roleId = this.#selectedRoleId();
    if (!roleId) return;

    const permissionIds = collectSaveIds(
      this.#menuTree(),
      this.#selectedLeafIds(),
      this.#assignedActionIds(),
      this.#hiddenActionsByMenuId()
    );

    this.#saving.set(true);
    this.#pageError.set(null);
    this.#saveSuccess.set(null);

    this.repository
      .updateRolePermissions({ roleId, permissionIds })
      .pipe(finalize(() => this.#saving.set(false)))
      .subscribe({
        next: () => {
          this.#initialLeafIds.set(new Set(this.#selectedLeafIds()));
          this.#saveSuccess.set('Los permisos del rol se guardaron correctamente.');
        },
        error: (err: unknown) => this.#pageError.set(apiErrorMessage(err)),
      });
  }
}
