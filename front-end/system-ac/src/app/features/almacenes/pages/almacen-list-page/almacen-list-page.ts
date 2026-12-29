import { ChangeDetectionStrategy, Component, OnInit, computed, inject, signal } from '@angular/core';
import { findNavActions } from '../../../../layout/nav-items';
import { NavService } from '../../../../layout/nav.service';
import { AlmacenFormModal } from '../../components/almacen-form-modal/almacen-form-modal';
import { AlmacenTable } from '../../components/almacen-table/almacen-table';
import { AlmacenFacade } from '../../data-access/almacen.facade';
import { Almacen, SaveAlmacenPayload } from '../../models/almacen.model';

@Component({
  selector: 'app-almacen-list-page',
  imports: [AlmacenTable, AlmacenFormModal],
  providers: [AlmacenFacade],
  templateUrl: './almacen-list-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AlmacenListPage implements OnInit {
  protected readonly facade = inject(AlmacenFacade);
  private readonly nav = inject(NavService);

  private readonly actions = computed(() =>
    findNavActions(this.nav.items(), '/inventario/almacenes')
  );
  protected readonly canCreate = computed(() => this.actions().includes('nuevo'));
  protected readonly canEdit = computed(() => this.actions().includes('editar'));
  protected readonly canDelete = computed(() => this.actions().includes('eliminar'));

  protected readonly editingModalOpen = signal(false);
  protected readonly editingAlmacen = signal<Almacen | null>(null);
  protected readonly deletingAlmacen = signal<Almacen | null>(null);

  ngOnInit(): void {
    this.facade.loadAll();
  }

  protected openNew(): void {
    this.facade.clearFormError();
    this.editingAlmacen.set(null);
    this.editingModalOpen.set(true);
  }

  protected openEdit(almacen: Almacen): void {
    this.facade.clearFormError();
    this.editingAlmacen.set(almacen);
    this.editingModalOpen.set(true);
  }

  protected closeFormModal(): void {
    this.editingModalOpen.set(false);
    this.editingAlmacen.set(null);
  }

  protected onSave(payload: SaveAlmacenPayload): void {
    const editingId = this.editingAlmacen()?.id ?? null;
    this.facade.save(payload, editingId, () => this.closeFormModal());
  }

  protected confirmDelete(): void {
    const target = this.deletingAlmacen();
    if (!target) return;
    this.facade.remove(target.id, () => this.deletingAlmacen.set(null));
  }
}
