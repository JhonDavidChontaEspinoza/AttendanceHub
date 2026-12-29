import * as XLSX from 'xlsx';
import { KardexImportParsedResult, KardexImportRow } from '../models/producto.model';

export type { KardexImportParsedResult, KardexImportRow };

export function parseCleanNumber(val: unknown): number {
  if (typeof val === 'number') {
    return Number.isFinite(val) ? Math.max(0, val) : 0;
  }
  if (!val) return 0;
  let str = String(val).trim();
  // Remover prefijos de moneda como S/, $, comas y espacios
  str = str.replace(/^[Ss]\/\.?|\$|\s/g, '').replace(/,/g, '');
  const num = parseFloat(str);
  return Number.isFinite(num) ? Math.max(0, num) : 0;
}

const MONTH_NAMES: Record<string, string> = {
  ene: '01',
  jan: '01',
  feb: '02',
  mar: '03',
  abr: '04',
  apr: '04',
  may: '05',
  jun: '06',
  jul: '07',
  ago: '08',
  aug: '08',
  set: '09',
  sep: '09',
  oct: '10',
  nov: '11',
  dic: '12',
  dec: '12',
};

function tryExtractDate(headerText: string): string | undefined {
  // Ej: "Stock Físico 01-May-23" o "01-May-2023" o "2023-05-01"
  const isoMatch = headerText.match(/(\d{4})-(\d{2})-(\d{2})/);
  if (isoMatch) return `${isoMatch[1]}-${isoMatch[2]}-${isoMatch[3]}`;

  const textDateMatch = headerText.match(/(\d{1,2})[-/ ]([A-Za-z]{3})[-/ ](\d{2,4})/);
  if (textDateMatch) {
    const day = textDateMatch[1].padStart(2, '0');
    const monthStr = textDateMatch[2].toLowerCase();
    const month = MONTH_NAMES[monthStr] ?? '05';
    let year = textDateMatch[3];
    if (year.length === 2) year = `20${year}`;
    return `${year}-${month}-${day}`;
  }
  return undefined;
}

export async function parseKardexExcel(file: File): Promise<KardexImportParsedResult> {
  const buffer = await file.arrayBuffer();
  const workbook = XLSX.read(buffer, { type: 'array' });

  if (!workbook.SheetNames.length) {
    throw new Error('El archivo Excel no contiene hojas de cálculo.');
  }

  const sheet = workbook.Sheets[workbook.SheetNames[0]];
  const rows = XLSX.utils.sheet_to_json(sheet, { header: 1, defval: '' }) as unknown[][];

  if (!rows || rows.length === 0) {
    throw new Error('La hoja de cálculo está vacía.');
  }

  // Buscar fila de encabezado
  let headerIndex = -1;
  let colCodigo = -1;
  let colDescripcion = -1;
  let colUdm = -1;
  let colStock = -1;
  let colCosto = -1;
  let fechaDetectada: string | undefined;

  for (let i = 0; i < Math.min(rows.length, 25); i++) {
    const r = rows[i];
    if (!Array.isArray(r)) continue;

    const cIdx = r.findIndex((cell) => {
      const s = String(cell ?? '').trim().toUpperCase();
      return s === 'CODIGO' || s === 'CÓDIGO';
    });

    const dIdx = r.findIndex((cell) => {
      const s = String(cell ?? '').trim().toUpperCase();
      return s.includes('DESCRIP');
    });

    if (cIdx !== -1 && dIdx !== -1) {
      headerIndex = i;
      colCodigo = cIdx;
      colDescripcion = dIdx;

      // Buscar UDM
      colUdm = r.findIndex((cell) => {
        const s = String(cell ?? '').trim().toUpperCase();
        return s === 'UDM' || s === 'UM' || s === 'UNIDAD' || s === 'U.M.';
      });

      // Buscar Stock
      colStock = r.findIndex((cell) => {
        const s = String(cell ?? '').trim().toUpperCase();
        return s.includes('STOCK') || s.includes('FISICO') || s.includes('FÍSICO') || s.includes('CANT');
      });

      // Buscar Costo
      colCosto = r.findIndex((cell) => {
        const s = String(cell ?? '').trim().toUpperCase();
        return s === 'COSTO' || s.includes('COSTO TOTAL') || s === 'TOTAL' || s === 'VALOR';
      });

      if (colStock !== -1) {
        fechaDetectada = tryExtractDate(String(r[colStock] ?? ''));
      }
      break;
    }
  }

  if (headerIndex === -1 || colCodigo === -1 || colDescripcion === -1) {
    throw new Error('No se encontraron las columnas CODIGO y DESCRIPCIÓN en el archivo Excel.');
  }

  // Fallbacks para UDM, Stock y Costo si no se detectaron por encabezado exacto
  if (colUdm === -1) {
    colUdm = colDescripcion + 2;
  }
  if (colStock === -1) {
    colStock = colUdm + 1;
  }
  if (colCosto === -1) {
    colCosto = colStock + 1;
  }

  const items: KardexImportRow[] = [];
  const seenCodes = new Set<string>();
  let totalValorizado = 0;

  for (let i = headerIndex + 1; i < rows.length; i++) {
    const r = rows[i];
    if (!Array.isArray(r) || !r.length) continue;

    const rawCodigo = String(r[colCodigo] ?? '').trim();
    const rawDesc = String(r[colDescripcion] ?? '').trim();

    if (!rawCodigo && !rawDesc) continue;

    // Si llega a la fila TOTAL o TOTALES, detenemos la lectura del inventario inicial
    const upperCod = rawCodigo.toUpperCase();
    const upperDesc = rawDesc.toUpperCase();
    if (upperCod.startsWith('TOTAL') || upperDesc.startsWith('TOTAL')) {
      break;
    }

    if (!rawCodigo) continue;

    // Evitar duplicados de código
    if (seenCodes.has(upperCod)) {
      continue;
    }
    seenCodes.add(upperCod);

    const udmRaw = colUdm !== -1 && r[colUdm] !== undefined ? String(r[colUdm]).trim() : '';
    const udm = udmRaw || 'UND';

    const stock = colStock !== -1 ? parseCleanNumber(r[colStock]) : 0;
    const costoTotal = colCosto !== -1 ? parseCleanNumber(r[colCosto]) : 0;

    items.push({
      codigo: rawCodigo,
      descripcion: rawDesc || rawCodigo,
      udm,
      stock,
      costoTotal,
    });

    if (stock > 0) {
      totalValorizado += costoTotal;
    }
  }

  const totalConStock = items.filter((x) => x.stock > 0).length;
  const totalSinStock = items.length - totalConStock;

  return {
    items,
    totalProductos: items.length,
    totalConStock,
    totalSinStock,
    totalValorizado: Math.round(totalValorizado * 100) / 100,
    fechaDetectada,
  };
}
