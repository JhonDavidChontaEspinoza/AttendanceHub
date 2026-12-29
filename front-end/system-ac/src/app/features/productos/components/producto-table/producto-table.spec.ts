import { Component, signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, expect, it, vi } from 'vitest';
import { PaginationState } from '@tanstack/angular-table';
import { Producto } from '../../models/producto.model';
import { ProductoTable } from './producto-table';

@Component({
  imports: [ProductoTable],
  template: `
    <app-producto-table
      [productos]="productos()"
      [total]="total()"
      [pageIndex]="pageIndex()"
      [pageSize]="pageSize()"
      [loading]="loading()"
      [canEdit]="canEdit()"
      [canDelete]="canDelete()"
      (editRequested)="onEdit($event)"
      (deleteRequested)="onDelete($event)"
      (paginationChange)="onPaginationChange($event)"
    />
  `,
})
class TestHostComponent {
  readonly productos = signal<Producto[]>([]);
  readonly total = signal<number | undefined>(undefined);
  readonly pageIndex = signal(0);
  readonly pageSize = signal(10);
  readonly loading = signal(false);
  readonly canEdit = signal(false);
  readonly canDelete = signal(false);

  readonly onEdit = vi.fn();
  readonly onDelete = vi.fn();
  readonly onPaginationChange = vi.fn();
}

function createDummyProducts(count: number): Producto[] {
  return Array.from({ length: count }, (_, i) => ({
    id: i + 1,
    codigo: `00102010000${i}`,
    nombre: `Producto ${i + 1}`,
    precio: 10 + i,
    unidadMedidaId: 1,
    unidadMedida: 'Kg',
    categoriaId: 1,
    categoria: 'Abarrotes',
  }));
}

describe('ProductoTable', () => {
  let fixture: ComponentFixture<TestHostComponent>;
  let host: TestHostComponent;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [TestHostComponent],
    });
    fixture = TestBed.createComponent(TestHostComponent);
    host = fixture.componentInstance;
  });

  it('muestra "Sin registros" y "0 registros" cuando la lista está vacía', () => {
    host.productos.set([]);
    fixture.detectChanges();

    const text = fixture.nativeElement.textContent;
    expect(text).toContain('Sin registros');
    expect(text).toContain('0 registros');
  });

  it('renderiza productos y pagina en modo cliente cuando total no está definido', () => {
    host.productos.set(createDummyProducts(15));
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    const rows = compiled.querySelectorAll('tbody tr');
    expect(rows.length).toBe(10);
    expect(compiled.textContent).toContain('Producto 1');
    expect(compiled.textContent).toContain('Producto 10');
    expect(compiled.textContent).not.toContain('Producto 11');
    expect(compiled.textContent).toContain('Mostrando 1–10 de 15');
    expect(compiled.textContent).toContain('Página 1 de 2');
  });

  it('permite avanzar y retroceder en modo cliente', () => {
    host.productos.set(createDummyProducts(15));
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    const buttons = compiled.querySelectorAll<HTMLButtonElement>('.btn-pill');
    const anteriorBtn = Array.from(buttons).find((b) => b.textContent?.includes('Anterior'))!;
    const siguienteBtn = Array.from(buttons).find((b) => b.textContent?.includes('Siguiente'))!;

    expect(anteriorBtn.disabled).toBe(true);
    expect(siguienteBtn.disabled).toBe(false);

    // Navegar a la página 2
    siguienteBtn.click();
    fixture.detectChanges();

    const rowsPage2 = compiled.querySelectorAll('tbody tr');
    expect(rowsPage2.length).toBe(5);
    expect(compiled.textContent).toContain('Producto 11');
    expect(compiled.textContent).toContain('Producto 15');
    expect(compiled.textContent).toContain('Mostrando 11–15 de 15');
    expect(compiled.textContent).toContain('Página 2 de 2');
    expect(siguienteBtn.disabled).toBe(true);
    expect(anteriorBtn.disabled).toBe(false);

    // Regresar a la página 1
    anteriorBtn.click();
    fixture.detectChanges();

    const rowsPage1 = compiled.querySelectorAll('tbody tr');
    expect(rowsPage1.length).toBe(10);
    expect(compiled.textContent).toContain('Producto 1');
    expect(compiled.textContent).toContain('Mostrando 1–10 de 15');
    expect(compiled.textContent).toContain('Página 1 de 2');
  });

  it('soporta paginación por servidor con 3000 registros totales', () => {
    host.productos.set(createDummyProducts(10));
    host.total.set(3000);
    host.pageIndex.set(0);
    host.pageSize.set(10);
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.textContent).toContain('Mostrando 1–10 de 3000');
    expect(compiled.textContent).toContain('Página 1 de 300');

    const buttons = compiled.querySelectorAll<HTMLButtonElement>('.btn-pill');
    const anteriorBtn = Array.from(buttons).find((b) => b.textContent?.includes('Anterior'))!;
    const siguienteBtn = Array.from(buttons).find((b) => b.textContent?.includes('Siguiente'))!;

    expect(anteriorBtn.disabled).toBe(true);
    expect(siguienteBtn.disabled).toBe(false);

    // Clic en Siguiente emite evento de paginación
    siguienteBtn.click();
    expect(host.onPaginationChange).toHaveBeenCalledWith({ pageIndex: 1, pageSize: 10 });

    // Cambiar selector de filas a 100 emite evento de cambio de tamaño
    const select = compiled.querySelector<HTMLSelectElement>('#producto-page-size')!;
    select.value = '100';
    select.dispatchEvent(new Event('change'));
    expect(host.onPaginationChange).toHaveBeenCalledWith({ pageIndex: 0, pageSize: 100 });
  });

  it('emite editRequested y deleteRequested al hacer clic en los botones de acción', () => {
    const data = createDummyProducts(2);
    host.productos.set(data);
    host.canEdit.set(true);
    host.canDelete.set(true);
    fixture.detectChanges();

    const compiled = fixture.nativeElement as HTMLElement;
    const editBtns = compiled.querySelectorAll<HTMLButtonElement>('.btn-pill-outline');
    const deleteBtns = compiled.querySelectorAll<HTMLButtonElement>('.btn-pill-danger');

    const editar = Array.from(editBtns).find((b) => b.textContent?.trim() === 'Editar')!;
    const eliminar = Array.from(deleteBtns).find((b) => b.textContent?.trim() === 'Eliminar')!;

    editar.click();
    expect(host.onEdit).toHaveBeenCalledWith(data[0]);

    eliminar.click();
    expect(host.onDelete).toHaveBeenCalledWith(data[0]);
  });
});
