import { ChangeDetectionStrategy, Component, OnInit, computed, inject, signal } from '@angular/core';
import { findNavActions } from '../../../../layout/nav-items';
import { NavService } from '../../../../layout/nav.service';
import { OperacionFormModal } from '../../components/operacion-form-modal/operacion-form-modal';
import { OperacionTable } from '../../components/operacion-table/operacion-table';
import { OperacionFacade } from '../../data-access/operacion.facade';
import { Operacion, SaveOperacionPayload } from '../../models/operacion.model';

@Component({
  selector: 'app-operacion-list-page',
  imports: [OperacionTable, OperacionFormModal],
  providers: [OperacionFacade],
  templateUrl: './operacion-list-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class OperacionListPage implements OnInit {
  protected readonly facade = inject(OperacionFacade);
  private readonly nav = inject(NavService);

  private readonly actions = computed(() =>
    findNavActions(this.nav.items(), '/maestros/operaciones')
  );
  protected readonly canCreate = computed(() => this.actions().includes('nuevo'));
  protected readonly canEdit = computed(() => this.actions().includes('editar'));
  protected readonly canDelete = computed(() => this.actions().includes('eliminar'));

  protected readonly editingModalOpen = signal(false);
  protected readonly editingOperacion = signal<Operacion | null>(null);
  protected readonly deletingOperacion = signal<Operacion | null>(null);

  ngOnInit(): void {
    this.facade.loadAll();
  }

  protected openNew(): void {
    this.facade.clearFormError();
    this.editingOperacion.set(null);
    this.editingModalOpen.set(true);
  }

  protected openEdit(operacion: Operacion): void {
    this.facade.clearFormError();
    this.editingOperacion.set(operacion);
    this.editingModalOpen.set(true);
  }

  protected closeFormModal(): void {
    this.editingModalOpen.set(false);
    this.editingOperacion.set(null);
  }

  protected onSave(payload: SaveOperacionPayload): void {
    const editingId = this.editingOperacion()?.id ?? null;
    this.facade.save(payload, editingId, () => this.closeFormModal());
  }

  protected confirmDelete(): void {
    const target = this.deletingOperacion();
    if (!target) return;
    this.facade.remove(target.id, () => this.deletingOperacion.set(null));
  }
}
