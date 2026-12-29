export interface MonthDateRange {
  from: string;
  to: string;
}

/**
 * Retorna el primer y último día del mes en formato ISO 'YYYY-MM-DD'.
 * Por defecto toma la fecha actual del sistema como referencia.
 */
export function getCurrentMonthDateRange(reference: Date = new Date()): MonthDateRange {
  const year = reference.getFullYear();
  const month = reference.getMonth(); // 0-based: 0 (Enero) a 11 (Diciembre)
  const lastDay = new Date(year, month + 1, 0).getDate();
  const mm = String(month + 1).padStart(2, '0');
  const dd = String(lastDay).padStart(2, '0');
  return {
    from: `${year}-${mm}-01`,
    to: `${year}-${mm}-${dd}`,
  };
}

export const currentMonthDateRange = getCurrentMonthDateRange;
export const getCurrentMonthRange = getCurrentMonthDateRange;
