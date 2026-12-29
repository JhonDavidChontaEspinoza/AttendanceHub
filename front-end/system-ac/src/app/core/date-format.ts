const ISO_DATE_ONLY = /^(\d{4})-(\d{2})-(\d{2})$/;
const ISO_MIDNIGHT_UTC = /^(\d{4})-(\d{2})-(\d{2})T00:00:00(?:\.0+)?(?:Z|[+-]00:00)?$/;
const ISO_DATE_PREFIX = /^(\d{4})-(\d{2})-(\d{2})/;
const DISPLAY_DATE_ONLY = /^(\d{2})\/(\d{2})\/(\d{4})$/;

function toValidatedIso(year: number, month: number, day: number): string | null {
  if (month < 1 || month > 12 || day < 1 || day > 31) return null;
  const check = new Date(year, month - 1, day);
  if (check.getFullYear() !== year || check.getMonth() !== month - 1 || check.getDate() !== day) {
    return null;
  }
  return `${String(year).padStart(4, '0')}-${String(month).padStart(2, '0')}-${String(day).padStart(2, '0')}`;
}

/**
 * Parsea texto de fecha ingresado en formato DD/MM/AAAA (o ISO yyyy-MM-dd)
 * validando que sea una fecha de calendario válida y retorna yyyy-MM-dd, o null.
 */
export function parseDateInput(value: string): string | null {
  const trimmed = value.trim();
  const displayMatch = DISPLAY_DATE_ONLY.exec(trimmed);
  if (displayMatch) {
    return toValidatedIso(Number(displayMatch[3]), Number(displayMatch[2]), Number(displayMatch[1]));
  }
  const isoMatch = ISO_DATE_ONLY.exec(trimmed);
  if (isoMatch) {
    return toValidatedIso(Number(isoMatch[1]), Number(isoMatch[2]), Number(isoMatch[3]));
  }
  return null;
}

/**
 * Convierte fechas ISO a DD/MM/AAAA:
 * - Si es solo fecha (yyyy-MM-dd) o medianoche UTC (yyyy-MM-ddT00:00:00Z), preserva el día exacto sin desplazar por zona horaria.
 * - Si incluye hora distinta de medianoche UTC (ej. 2026-11-08T01:30:00Z registrado a las 20:30 hora local del 2026-11-07),
 *   formatea usando la fecha en la zona horaria local del usuario.
 */
export function formatDate(value: unknown): string {
  if (typeof value !== 'string') return '';
  const trimmed = value.trim();
  const dateOnlyMatch = ISO_DATE_ONLY.exec(trimmed) ?? ISO_MIDNIGHT_UTC.exec(trimmed);
  if (dateOnlyMatch) {
    return `${dateOnlyMatch[3]}/${dateOnlyMatch[2]}/${dateOnlyMatch[1]}`;
  }
  if (ISO_DATE_PREFIX.test(trimmed)) {
    const parsed = new Date(trimmed);
    if (!Number.isNaN(parsed.getTime())) {
      const day = String(parsed.getDate()).padStart(2, '0');
      const month = String(parsed.getMonth() + 1).padStart(2, '0');
      const year = parsed.getFullYear();
      return `${day}/${month}/${year}`;
    }
  }
  const fallbackMatch = ISO_DATE_PREFIX.exec(trimmed);
  return fallbackMatch ? `${fallbackMatch[3]}/${fallbackMatch[2]}/${fallbackMatch[1]}` : value;
}

/** Reduce fechas a medianoche UTC (p. ej. 2026-11-02T00:00:00Z) a yyyy-MM-dd; otros valores quedan intactos. */
export function toDateOnly(value: string): string {
  const match = ISO_MIDNIGHT_UTC.exec(value);
  return match ? `${match[1]}-${match[2]}-${match[3]}` : value;
}

export {
  type MonthDateRange,
  getCurrentMonthDateRange,
  currentMonthDateRange,
  getCurrentMonthRange,
} from './date-range';
