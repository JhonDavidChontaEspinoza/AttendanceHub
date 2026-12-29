import { ChangeDetectionStrategy, Component, OnInit, inject } from '@angular/core';
import { LucideDynamicIcon } from '@lucide/angular';
import { SelectComponent } from '../../../../shared';
import { PermisoTree } from '../../components/permiso-tree/permiso-tree';
import { PermisoFacade } from '../../data-access/permiso.facade';
import { PermissionTreeNode } from '../../models/permiso.model';

@Component({
  selector: 'app-permiso-matrix-page',
  imports: [SelectComponent, PermisoTree, LucideDynamicIcon],
  providers: [PermisoFacade],
  templateUrl: './permiso-matrix-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PermisoMatrixPage implements OnInit {
  protected readonly facade = inject(PermisoFacade);

  ngOnInit(): void {
    this.facade.loadRoles();
  }

  protected onRoleChange(roleId: string | null): void {
    this.facade.selectRole(roleId);
  }

  protected onNodeToggled(node: PermissionTreeNode): void {
    this.facade.toggleNode(node);
  }

  protected revertChanges(): void {
    this.facade.revertChanges();
  }

  protected save(): void {
    this.facade.save();
  }
}
