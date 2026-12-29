import type { Row } from '../../maestros/master-data.service';

export type { Row };

export type MealKey = 'desayuno' | 'almuerzo' | 'cena';
export type RequestField = 'requestDate' | 'productionDate';
export type SelectionField = 'warehouseId' | 'operationId';
export type RequisitionStatusAction = 'aprobar' | 'despachar' | 'anular';

export interface IngredientLine {
  id: number;
  productId: number | null;
  code: string;
  description: string;
  unit: string;
  price: number | null;
  quantities: Record<MealKey, number | null>;
}

export interface RequestDetails {
  requestDate: string;
  productionDate: string;
  operationId: number | null;
  warehouseId: number | null;
  requisitionType: number | null;
  servings: Record<MealKey, number>;
}

export interface MealSummary {
  key: MealKey;
  label: string;
  servings: number;
  budgetPerServing: number | null;
  budgetTotal: number | null;
  operationalTotal: number;
  operationalPerServing: number;
  exceedsBudget: boolean;
  missingBudget: boolean;
}

export interface MealReport {
  key: MealKey;
  label: string;
  servings: number;
  budgetPerServing: number;
  budgetTotal: number;
  total: number;
  perServing: number;
  exceeds: boolean;
}

export interface ProductReport {
  code: string;
  name: string;
  unit: string;
  unitCost: number;
  desayuno: number;
  almuerzo: number;
  cena: number;
  special: number;
  quantity: number;
  total: number;
}

export interface RequisitionReport {
  id: number;
  requester?: string;
  aprobadoPor?: string;
  despachadoPor?: string;
  operation: string;
  warehouse: string;
  requestDate: string;
  productionDate: string;
  meals: MealReport[];
  products: ProductReport[];
  grandTotal: number;
}

export const MEALS: { key: MealKey; label: string }[] = [
  { key: 'desayuno', label: 'Desayuno' },
  { key: 'almuerzo', label: 'Almuerzo' },
  { key: 'cena', label: 'Cena' },
];
