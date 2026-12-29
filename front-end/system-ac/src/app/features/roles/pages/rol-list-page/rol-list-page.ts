import { ChangeDetectionStrategy, Component, OnInit, computed, inject, signal } from '@angular/core';
import { LucideDynamicIcon } from '@lucide/angular';
import { findNavActions } from '../../../../layout/nav-items';
import { NavService } from '../../../../layout/nav.service';
import { RolFormModal } from '../../components/rol-form-modal/rol-form-modal';
import { RolTable } from '../../components/rol-table/rol-table';
import { RolFacade } from '../../data-access/rol.facade';
import { Rol, SaveRolFormValue } from '../../models/rol.model';

@Component({
  selector: 'app-rol-list-page',
  imports: [RolTable, RolFormModal, LucideDynamicIcon],
  providers: [RolFacade],
  templateUrl: './rol-list-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RolListPage implements OnInit {
  protected readonly facade = inject(RolFacade);
  private readonly nav = inject(NavService);

  private readonly actions = computed(() =>
    findNavActions(this.nav.items(), '/administracion/roles')
  );
  protected readonly canCreate = computed(() => this.actions().includes('nuevo'));
  protected readonly canEdit = computed(() => this.actions().includes('editar'));
  protected readonly canDelete = computed(() => this.actions().includes('eliminar'));

  protected readonly editingModalOpen = signal(false);
  protected readonly editingRol = signal<Rol | null>(null);
  protected readonly deletingRol = signal<Rol | null>(null);

  ngOnInit(): void {
    this.facade.loadAll();
  }

  protected openNew(): void {
    this.facade.clearFormError();
    this.editingRol.set(null);
    this.editingModalOpen.set(true);
  }

  protected openEdit(rol: Rol): void {
    this.facade.clearFormError();
    this.editingRol.set(rol);
    this.editingModalOpen.set(true);
  }

  protected closeFormModal(): void {
    this.editingModalOpen.set(false);
    this.editingRol.set(null);
  }

  protected onSave(payload: SaveRolFormValue): void {
    const editingId = this.editingRol()?.id ?? null;
    this.facade.save(payload, editingId, () => this.closeFormModal());
  }

  protected confirmDelete(): void {
    const target = this.deletingRol();
    if (!target) return;
    this.facade.remove(target.id, () => this.deletingRol.set(null));
  }
}
