import { ChangeDetectionStrategy, Component, OnInit, computed, inject, signal } from '@angular/core';
import { findNavActions } from '../../../../layout/nav-items';
import { NavService } from '../../../../layout/nav.service';
import { ProductoFormModal } from '../../components/producto-form-modal/producto-form-modal';
import { ProductoImportModal } from '../../components/producto-import-modal/producto-import-modal';
import { ProductoTable } from '../../components/producto-table/producto-table';
import { ProductoFacade } from '../../data-access/producto.facade';
import { Producto, SaveProductoPayload } from '../../models/producto.model';

@Component({
  selector: 'app-producto-list-page',
  imports: [ProductoTable, ProductoFormModal, ProductoImportModal],
  providers: [ProductoFacade],
  templateUrl: './producto-list-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProductoListPage implements OnInit {
  protected readonly facade = inject(ProductoFacade);
  private readonly nav = inject(NavService);

  private readonly actions = computed(() =>
    findNavActions(this.nav.items(), '/inventario/productos')
  );
  protected readonly canCreate = computed(() => this.actions().includes('nuevo'));
  protected readonly canEdit = computed(() => this.actions().includes('editar'));
  protected readonly canDelete = computed(() => this.actions().includes('eliminar'));

  protected readonly editingModalOpen = signal(false);
  protected readonly editingProducto = signal<Producto | null>(null);
  protected readonly deletingProducto = signal<Producto | null>(null);
  protected readonly importingKardex = signal(false);

  ngOnInit(): void {
    this.facade.loadInitialData();
  }

  protected openNew(): void {
    this.facade.clearFormError();
    this.editingProducto.set(null);
    this.editingModalOpen.set(true);
  }

  protected openEdit(producto: Producto): void {
    this.facade.clearFormError();
    this.editingProducto.set(producto);
    this.editingModalOpen.set(true);
  }

  protected closeFormModal(): void {
    this.editingModalOpen.set(false);
    this.editingProducto.set(null);
  }

  protected onSave(payload: SaveProductoPayload): void {
    const editingId = this.editingProducto()?.id ?? null;
    this.facade.save(payload, editingId, () => this.closeFormModal());
  }

  protected confirmDelete(): void {
    const target = this.deletingProducto();
    if (!target) return;
    this.facade.remove(target.id, () => this.deletingProducto.set(null));
  }
}
