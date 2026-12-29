import { describe, expect, it } from 'vitest';
import * as XLSX from 'xlsx';
import { parseCleanNumber, parseKardexExcel } from './kardex-import-parser';

describe('KardexImportParser', () => {
  it('parseCleanNumber maneja monedas, comas y espacios', () => {
    expect(parseCleanNumber('S/ 18.00')).toBe(18);
    expect(parseCleanNumber('S/. 120.50')).toBe(120.5);
    expect(parseCleanNumber('S/ 1,000.00')).toBe(1000);
    expect(parseCleanNumber(' 23.00 ')).toBe(23);
    expect(parseCleanNumber('0')).toBe(0);
    expect(parseCleanNumber('')).toBe(0);
    expect(parseCleanNumber(null)).toBe(0);
    expect(parseCleanNumber(45.5)).toBe(45.5);
  });

  it('parseKardexExcel lee hoja de cálculo con inventario inicial y respeta TOTAL', async () => {
    const data = [
      ['', '', ''],
      ['CODIGO', 'DESCRIPCIÓN', '', 'UDM', 'Stock Físico 01-May-23', 'COSTO'],
      ['001020100000', 'KION', '', 'Kg', '2.00', 'S/ 18.00'],
      ['001020900000', 'RABANITO', '', 'Kg', '30.00', 'S/ 120.00'],
      ['001021100002', 'ZANAHORIA SERRANA SELECCIONADA', '', 'Kg', '0', '0'],
      ['TOTAL', '', '', '', '', 'S/ 138.00'],
      ['001020100000', 'KION DUPLICADO O TABLA SIGUIENTE', '', 'Kg', '10', '100'],
    ];

    const ws = XLSX.utils.aoa_to_sheet(data);
    const wb = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Kardex');
    const u8 = XLSX.write(wb, { type: 'array', bookType: 'xlsx' });
    const file = new File([u8], 'kardex.xlsx', {
      type: 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
    });

    const result = await parseKardexExcel(file);

    expect(result.totalProductos).toBe(3);
    expect(result.totalConStock).toBe(2);
    expect(result.totalSinStock).toBe(1);
    expect(result.totalValorizado).toBe(138);
    expect(result.fechaDetectada).toBe('2023-05-01');

    expect(result.items[0]).toEqual({
      codigo: '001020100000',
      descripcion: 'KION',
      udm: 'Kg',
      stock: 2,
      costoTotal: 18,
    });

    expect(result.items[2]).toEqual({
      codigo: '001021100002',
      descripcion: 'ZANAHORIA SERRANA SELECCIONADA',
      udm: 'Kg',
      stock: 0,
      costoTotal: 0,
    });
  });
});
