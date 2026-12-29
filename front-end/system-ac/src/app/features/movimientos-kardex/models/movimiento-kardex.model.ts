import type { Row } from '../../maestros/master-data.service';

export type { Row };

export type MovementKind = 'entrada' | 'ajuste' | 'transferencia';
export type KardexKind = 'fisico' | 'valorizado';
export type OperationsTab = 'movements' | 'kardex' | 'period';

export interface MovementLine {
  id: number;
  productId: number | null;
  quantity: number | null;
  unitCost: number | null;
}

export function localDateTime(): string {
  const date = new Date();
  const local = new Date(date.getTime() - date.getTimezoneOffset() * 60_000);
  return local.toISOString().slice(0, 16);
}

export function emptyMovementLine(id: number): MovementLine {
  return { id, productId: null, quantity: null, unitCost: null };
}
