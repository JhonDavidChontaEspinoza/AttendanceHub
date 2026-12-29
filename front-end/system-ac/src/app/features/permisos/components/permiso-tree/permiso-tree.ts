import { NgTemplateOutlet } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  effect,
  input,
  output,
  signal,
} from '@angular/core';
import { LucideDynamicIcon } from '@lucide/angular';
import { collectDescendantLeafIds } from '../../data-access/permiso.facade';
import { PermissionTreeNode } from '../../models/permiso.model';

@Component({
  selector: 'app-permiso-tree',
  imports: [NgTemplateOutlet, LucideDynamicIcon],
  templateUrl: './permiso-tree.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PermisoTree {
  readonly nodes = input.required<PermissionTreeNode[]>();
  readonly selectedLeafIds = input.required<ReadonlySet<number>>();
  readonly selectedLeafCount = input.required<number>();

  readonly nodeToggled = output<PermissionTreeNode>();

  private readonly expandedIds = signal<ReadonlySet<number>>(new Set());
  private initializedGroups = false;

  constructor() {
    effect(() => {
      const currentNodes = this.nodes();
      if (!this.initializedGroups && currentNodes.length > 0) {
        const groupIds = new Set<number>();
        const collectGroups = (items: readonly PermissionTreeNode[]) => {
          for (const item of items) {
            if (item.children.length > 0) {
              groupIds.add(item.id);
              collectGroups(item.children);
            }
          }
        };
        collectGroups(currentNodes);
        this.expandedIds.set(groupIds);
        this.initializedGroups = true;
      }
    });
  }

  protected isExpanded(id: number): boolean {
    return this.expandedIds().has(id);
  }

  protected toggleExpand(id: number): void {
    this.expandedIds.update((current) => {
      const next = new Set(current);
      if (!next.delete(id)) {
        next.add(id);
      }
      return next;
    });
  }

  protected groupStats(node: PermissionTreeNode): { selected: number; total: number } {
    const leaves = collectDescendantLeafIds(node);
    const selectedSet = this.selectedLeafIds();
    let selected = 0;
    for (const id of leaves) {
      if (selectedSet.has(id)) selected += 1;
    }
    return { selected, total: leaves.length };
  }

  protected isChecked(node: PermissionTreeNode): boolean {
    if (node.children.length === 0) {
      return this.selectedLeafIds().has(node.id);
    }
    const { selected, total } = this.groupStats(node);
    return total > 0 && selected === total;
  }

  protected isIndeterminate(node: PermissionTreeNode): boolean {
    if (node.children.length === 0) return false;
    const { selected, total } = this.groupStats(node);
    return selected > 0 && selected < total;
  }
}
