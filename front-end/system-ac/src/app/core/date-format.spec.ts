import { formatDate, getCurrentMonthDateRange, parseDateInput, toDateOnly } from './date-format';

describe('date-format', () => {
  it('formatea fechas ISO como DD/MM/AAAA', () => {
    expect(formatDate('2026-11-02T00:00:00Z')).toBe('02/11/2026');
    expect(formatDate('2026-11-02')).toBe('02/11/2026');
  });

  it('convierte timestamps UTC con hora a la fecha de la zona horaria local', () => {
    const localEvening = new Date(2026, 10, 7, 20, 30, 0);
    expect(formatDate(localEvening.toISOString())).toBe('07/11/2026');
  });

  it('devuelve vacío para valores no textuales', () => {
    expect(formatDate(null)).toBe('');
    expect(formatDate(undefined)).toBe('');
  });

  it('reduce medianoche UTC a yyyy-MM-dd', () => {
    expect(toDateOnly('2026-11-02T00:00:00Z')).toBe('2026-11-02');
    expect(toDateOnly('2026-11-02T10:30:00Z')).toBe('2026-11-02T10:30:00Z');
  });

  it('calcula correctamente el primer y último día del mes', () => {
    const nov2026 = getCurrentMonthDateRange(new Date(2026, 10, 15));
    expect(nov2026).toEqual({ from: '2026-11-01', to: '2026-11-30' });

    const febLeap = getCurrentMonthDateRange(new Date(2024, 1, 10));
    expect(febLeap).toEqual({ from: '2024-02-01', to: '2024-02-29' });

    const febNonLeap = getCurrentMonthDateRange(new Date(2025, 1, 10));
    expect(febNonLeap).toEqual({ from: '2025-02-01', to: '2025-02-28' });

    const current = getCurrentMonthDateRange();
    expect(current.from).toMatch(/^\d{4}-\d{2}-01$/);
    expect(current.to).toMatch(/^\d{4}-\d{2}-\d{2}$/);
  });

  it('parsea DD/MM/YYYY e ISO yyyy-MM-dd validando fechas reales de calendario', () => {
    expect(parseDateInput('06/11/2026')).toBe('2026-11-06');
    expect(parseDateInput('29/02/2024')).toBe('2024-02-29');
    expect(parseDateInput('2026-11-06')).toBe('2026-11-06');
    expect(parseDateInput('29/02/2025')).toBeNull();
    expect(parseDateInput('31/04/2026')).toBeNull();
    expect(parseDateInput('15/13/2026')).toBeNull();
    expect(parseDateInput('15/11/')).toBeNull();
  });
});
