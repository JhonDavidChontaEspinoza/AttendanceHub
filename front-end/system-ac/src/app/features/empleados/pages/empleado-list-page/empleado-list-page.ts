import { ChangeDetectionStrategy, Component, OnInit, computed, inject, signal } from '@angular/core';
import { findNavActions } from '../../../../layout/nav-items';
import { NavService } from '../../../../layout/nav.service';
import { EmpleadoFormModal } from '../../components/empleado-form-modal/empleado-form-modal';
import { EmpleadoTable } from '../../components/empleado-table/empleado-table';
import { EmpleadoFacade } from '../../data-access/empleado.facade';
import { Empleado, SaveEmpleadoPayload } from '../../models/empleado.model';

@Component({
  selector: 'app-empleado-list-page',
  imports: [EmpleadoTable, EmpleadoFormModal],
  providers: [EmpleadoFacade],
  templateUrl: './empleado-list-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EmpleadoListPage implements OnInit {
  protected readonly facade = inject(EmpleadoFacade);
  private readonly nav = inject(NavService);

  private readonly actions = computed(() =>
    findNavActions(this.nav.items(), '/maestros/empleados')
  );
  protected readonly canCreate = computed(() =>
    this.actions().length === 0 ? true : this.actions().includes('nuevo')
  );
  protected readonly canEdit = computed(() =>
    this.actions().length === 0 ? true : this.actions().includes('editar')
  );
  protected readonly canDelete = computed(() =>
    this.actions().length === 0 ? true : this.actions().includes('eliminar')
  );

  protected readonly editingModalOpen = signal(false);
  protected readonly editingEmpleado = signal<Empleado | null>(null);
  protected readonly deletingEmpleado = signal<Empleado | null>(null);

  ngOnInit(): void {
    this.facade.loadAll();
  }

  protected openNew(): void {
    this.facade.clearFormError();
    this.editingEmpleado.set(null);
    this.editingModalOpen.set(true);
  }

  protected openEdit(empleado: Empleado): void {
    this.facade.clearFormError();
    this.editingEmpleado.set(empleado);
    this.editingModalOpen.set(true);
  }

  protected closeFormModal(): void {
    this.editingModalOpen.set(false);
    this.editingEmpleado.set(null);
  }

  protected onSave(payload: SaveEmpleadoPayload): void {
    const editingId = this.editingEmpleado()?.id ?? null;
    this.facade.save(payload, editingId, () => this.closeFormModal());
  }

  protected confirmDelete(): void {
    const target = this.deletingEmpleado();
    if (!target) return;
    this.facade.remove(target.id, () => this.deletingEmpleado.set(null));
  }
}
