import { ChangeDetectionStrategy, Component, OnInit, computed, inject, signal } from '@angular/core';
import { findNavActions } from '../../../../layout/nav-items';
import { NavService } from '../../../../layout/nav.service';
import { UnidadMedidaFormModal } from '../../components/unidad-medida-form-modal/unidad-medida-form-modal';
import { UnidadMedidaTable } from '../../components/unidad-medida-table/unidad-medida-table';
import { UnidadMedidaFacade } from '../../data-access/unidad-medida.facade';
import { SaveUnidadMedidaPayload, UnidadMedida } from '../../models/unidad-medida.model';

@Component({
  selector: 'app-unidad-medida-list-page',
  imports: [UnidadMedidaTable, UnidadMedidaFormModal],
  providers: [UnidadMedidaFacade],
  templateUrl: './unidad-medida-list-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class UnidadMedidaListPage implements OnInit {
  protected readonly facade = inject(UnidadMedidaFacade);
  private readonly nav = inject(NavService);

  private readonly actions = computed(() =>
    findNavActions(this.nav.items(), '/maestros/unidades-medida')
  );
  protected readonly canCreate = computed(() => this.actions().includes('nuevo'));
  protected readonly canEdit = computed(() => this.actions().includes('editar'));
  protected readonly canDelete = computed(() => this.actions().includes('eliminar'));

  protected readonly editingModalOpen = signal(false);
  protected readonly editingUnidad = signal<UnidadMedida | null>(null);
  protected readonly deletingUnidad = signal<UnidadMedida | null>(null);

  ngOnInit(): void {
    this.facade.loadAll();
  }

  protected openNew(): void {
    this.facade.clearFormError();
    this.editingUnidad.set(null);
    this.editingModalOpen.set(true);
  }

  protected openEdit(unidad: UnidadMedida): void {
    this.facade.clearFormError();
    this.editingUnidad.set(unidad);
    this.editingModalOpen.set(true);
  }

  protected closeFormModal(): void {
    this.editingModalOpen.set(false);
    this.editingUnidad.set(null);
  }

  protected onSave(payload: SaveUnidadMedidaPayload): void {
    const editingId = this.editingUnidad()?.id ?? null;
    this.facade.save(payload, editingId, () => this.closeFormModal());
  }

  protected confirmDelete(): void {
    const target = this.deletingUnidad();
    if (!target) return;
    this.facade.remove(target.id, () => this.deletingUnidad.set(null));
  }
}
