import { ChangeDetectionStrategy, Component, OnInit, computed, inject, signal } from '@angular/core';
import { LucideDynamicIcon } from '@lucide/angular';
import { findNavActions } from '../../../../layout/nav-items';
import { NavService } from '../../../../layout/nav.service';
import { UsuarioFormModal } from '../../components/usuario-form-modal/usuario-form-modal';
import { UsuarioTable } from '../../components/usuario-table/usuario-table';
import { UsuarioFacade } from '../../data-access/usuario.facade';
import { SaveUsuarioFormValue, Usuario } from '../../models/usuario.model';

@Component({
  selector: 'app-usuario-list-page',
  imports: [UsuarioTable, UsuarioFormModal, LucideDynamicIcon],
  providers: [UsuarioFacade],
  templateUrl: './usuario-list-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class UsuarioListPage implements OnInit {
  protected readonly facade = inject(UsuarioFacade);
  private readonly nav = inject(NavService);

  private readonly actions = computed(() =>
    findNavActions(this.nav.items(), '/administracion/usuarios')
  );
  protected readonly canCreate = computed(() => this.actions().includes('nuevo'));
  protected readonly canEdit = computed(() => this.actions().includes('editar'));
  protected readonly canDelete = computed(() => this.actions().includes('eliminar'));

  protected readonly editingModalOpen = signal(false);
  protected readonly editingUsuario = signal<Usuario | null>(null);
  protected readonly deletingUsuario = signal<Usuario | null>(null);

  ngOnInit(): void {
    this.facade.loadInitialData();
  }

  protected openNew(): void {
    this.facade.clearFormError();
    this.editingUsuario.set(null);
    this.editingModalOpen.set(true);
  }

  protected openEdit(usuario: Usuario): void {
    this.facade.clearFormError();
    this.editingUsuario.set(usuario);
    this.editingModalOpen.set(true);
  }

  protected closeFormModal(): void {
    this.editingModalOpen.set(false);
    this.editingUsuario.set(null);
  }

  protected onSave(payload: SaveUsuarioFormValue): void {
    const editingId = this.editingUsuario()?.id ?? null;
    this.facade.save(payload, editingId, () => this.closeFormModal());
  }

  protected confirmDelete(): void {
    const target = this.deletingUsuario();
    if (!target) return;
    this.facade.remove(target.id, () => this.deletingUsuario.set(null));
  }
}
