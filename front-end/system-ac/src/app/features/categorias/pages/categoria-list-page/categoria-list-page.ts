import { ChangeDetectionStrategy, Component, OnInit, computed, inject, signal } from '@angular/core';
import { findNavActions } from '../../../../layout/nav-items';
import { NavService } from '../../../../layout/nav.service';
import { CategoriaFormModal } from '../../components/categoria-form-modal/categoria-form-modal';
import { CategoriaTable } from '../../components/categoria-table/categoria-table';
import { CategoriaFacade } from '../../data-access/categoria.facade';
import { Categoria, SaveCategoriaPayload } from '../../models/categoria.model';

@Component({
  selector: 'app-categoria-list-page',
  imports: [CategoriaTable, CategoriaFormModal],
  providers: [CategoriaFacade],
  templateUrl: './categoria-list-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CategoriaListPage implements OnInit {
  protected readonly facade = inject(CategoriaFacade);
  private readonly nav = inject(NavService);

  private readonly actions = computed(() =>
    findNavActions(this.nav.items(), '/inventario/categorias')
  );
  protected readonly canCreate = computed(() => this.actions().includes('nuevo'));
  protected readonly canEdit = computed(() => this.actions().includes('editar'));
  protected readonly canDelete = computed(() => this.actions().includes('eliminar'));

  protected readonly editingModalOpen = signal(false);
  protected readonly editingCategoria = signal<Categoria | null>(null);
  protected readonly deletingCategoria = signal<Categoria | null>(null);

  ngOnInit(): void {
    this.facade.loadAll();
  }

  protected openNew(): void {
    this.facade.clearFormError();
    this.editingCategoria.set(null);
    this.editingModalOpen.set(true);
  }

  protected openEdit(categoria: Categoria): void {
    this.facade.clearFormError();
    this.editingCategoria.set(categoria);
    this.editingModalOpen.set(true);
  }

  protected closeFormModal(): void {
    this.editingModalOpen.set(false);
    this.editingCategoria.set(null);
  }

  protected onSave(payload: SaveCategoriaPayload): void {
    const editingId = this.editingCategoria()?.id ?? null;
    this.facade.save(payload, editingId, () => this.closeFormModal());
  }

  protected confirmDelete(): void {
    const target = this.deletingCategoria();
    if (!target) return;
    this.facade.remove(target.id, () => this.deletingCategoria.set(null));
  }
}
