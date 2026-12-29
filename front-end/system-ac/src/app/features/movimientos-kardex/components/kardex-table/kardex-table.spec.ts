import { TestBed } from '@angular/core/testing';
import { describe, expect, it } from 'vitest';
import { KardexTable } from './kardex-table';

const rowsFisico = [
  {
    fecha: '2026-11-03T15:53:00Z',
    codigo: '001020300004',
    producto: 'CEBOLLA CABEZA BLANCA',
    entrada: 125,
    salida: null,
    saldo: 125,
    descripcion: 'COMPRA INICIAL',
    nombreYApellido: 'Arturo Velez',
  },
  {
    fecha: '2026-11-03T18:24:00Z',
    codigo: '001020300004',
    producto: 'CEBOLLA CABEZA BLANCA',
    entrada: null,
    salida: 15,
    saldo: 110,
    descripcion: 'VACEADO EN COLUMNA',
    nombreYApellido: 'Arturo Velez',
  },
];

const rowsValorizado = [
  {
    fecha: '2026-11-03T15:53:00Z',
    productoId: 5,
    codigo: '001',
    nombre: 'RES AGUJA',
    umd: 'KG',
    movimiento: 'Entrada',
    cantidad: 50,
    costoUnitario: 20,
    costoTotal: 1000,
    costoPromedioResultante: 20,
  },
];

describe('KardexTable', () => {
  function setupFisico(total: number) {
    const fixture = TestBed.createComponent(KardexTable);
    fixture.componentRef.setInput('reportKind', 'fisico');
    fixture.componentRef.setInput('rows', rowsFisico);
    fixture.componentRef.setInput('total', total);
    fixture.componentRef.setInput('pageIndex', 0);
    fixture.componentRef.setInput('pageSize', 2);
    fixture.detectChanges();
    return fixture;
  }

  it('renders fixed and scrollable columns for kardex fisico including Codigo and Producto', () => {
    const el: HTMLElement = setupFisico(2).nativeElement;
    const ths = Array.from(el.querySelectorAll('th')).map((th) => th.textContent?.trim());
    expect(ths).toEqual([
      'N°',
      'Fecha',
      'Código',
      'Producto',
      'Entrada',
      'Salida',
      'Saldo',
      'Descripción',
      'Nombre y apellido',
      'Cargo',
      'Firma',
      'Observación',
    ]);
    expect(el.querySelectorAll('tbody tr').length).toBe(2);
    expect(el.textContent).not.toContain('ID producto');
    expect(el.textContent).toContain('03/11/2026');
    expect(el.textContent).toContain('001020300004');
    expect(el.textContent).toContain('CEBOLLA CABEZA BLANCA');
    expect(el.textContent).toContain('125');
    expect(el.textContent).toContain('110');
  });

  it('excludes productoId in valorizado and adds row enumeration', () => {
    const fixture = TestBed.createComponent(KardexTable);
    fixture.componentRef.setInput('reportKind', 'valorizado');
    fixture.componentRef.setInput('rows', rowsValorizado);
    fixture.componentRef.setInput('total', 1);
    fixture.componentRef.setInput('pageIndex', 0);
    fixture.componentRef.setInput('pageSize', 10);
    fixture.detectChanges();

    const el: HTMLElement = fixture.nativeElement;
    const ths = Array.from(el.querySelectorAll('th')).map((th) => th.textContent?.trim());
    expect(ths).toEqual([
      'N°',
      'Fecha',
      'Código',
      'Producto',
      'UMD',
      'Movimiento',
      'Cantidad',
      'Costo unitario',
      'Costo total',
      'Costo promedio resultante',
    ]);
    expect(ths).not.toContain('ID producto');
    expect(ths).not.toContain('Producto Id');
    expect(el.textContent).toContain('KG');
    expect(el.textContent).toContain('Entrada');
  });

  it('emits the next page when the server has more rows', () => {
    const fixture = setupFisico(5);
    const emitted: unknown[] = [];
    fixture.componentInstance.paginationChange.subscribe((value) => emitted.push(value));
    const next = Array.from(fixture.nativeElement.querySelectorAll('button')).find(
      (button) => (button as HTMLElement).textContent?.includes('Siguiente'),
    ) as HTMLButtonElement;
    expect(next.disabled).toBe(false);
    next.click();
    expect(emitted).toEqual([{ pageIndex: 1, pageSize: 2 }]);
  });
});
