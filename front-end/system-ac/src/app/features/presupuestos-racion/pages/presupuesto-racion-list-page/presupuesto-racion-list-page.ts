import { ChangeDetectionStrategy, Component, OnInit, computed, inject, signal } from '@angular/core';
import { findNavActions } from '../../../../layout/nav-items';
import { NavService } from '../../../../layout/nav.service';
import { PresupuestoRacionFormModal } from '../../components/presupuesto-racion-form-modal/presupuesto-racion-form-modal';
import { PresupuestoRacionTable } from '../../components/presupuesto-racion-table/presupuesto-racion-table';
import { PresupuestoRacionFacade } from '../../data-access/presupuesto-racion.facade';
import {
  PresupuestoRacion,
  SavePresupuestoRacionPayload,
} from '../../models/presupuesto-racion.model';

@Component({
  selector: 'app-presupuesto-racion-list-page',
  imports: [PresupuestoRacionTable, PresupuestoRacionFormModal],
  providers: [PresupuestoRacionFacade],
  templateUrl: './presupuesto-racion-list-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PresupuestoRacionListPage implements OnInit {
  protected readonly facade = inject(PresupuestoRacionFacade);
  private readonly nav = inject(NavService);

  private readonly actions = computed(() =>
    findNavActions(this.nav.items(), '/maestros/presupuestos-racion')
  );
  protected readonly canCreate = computed(() => this.actions().includes('nuevo'));
  protected readonly canEdit = computed(() => this.actions().includes('editar'));
  protected readonly canDelete = computed(() => this.actions().includes('eliminar'));

  protected readonly editingModalOpen = signal(false);
  protected readonly editingPresupuesto = signal<PresupuestoRacion | null>(null);
  protected readonly deletingPresupuesto = signal<PresupuestoRacion | null>(null);

  ngOnInit(): void {
    this.facade.loadInitialData();
  }

  protected openNew(): void {
    this.facade.clearFormError();
    this.editingPresupuesto.set(null);
    this.editingModalOpen.set(true);
  }

  protected openEdit(presupuesto: PresupuestoRacion): void {
    this.facade.clearFormError();
    this.editingPresupuesto.set(presupuesto);
    this.editingModalOpen.set(true);
  }

  protected closeFormModal(): void {
    this.editingModalOpen.set(false);
    this.editingPresupuesto.set(null);
  }

  protected onSave(payload: SavePresupuestoRacionPayload): void {
    const editingId = this.editingPresupuesto()?.id ?? null;
    this.facade.save(payload, editingId, () => this.closeFormModal());
  }

  protected confirmDelete(): void {
    const target = this.deletingPresupuesto();
    if (!target) return;
    this.facade.remove(target.id, () => this.deletingPresupuesto.set(null));
  }
}
