import { Injectable, computed, inject, signal } from '@angular/core';
import { finalize, map, switchMap, tap } from 'rxjs';
import { apiErrorMessage } from '../../../core/system-api.service';
import { MasterDataService, Row, apiRecords, matchesMeal } from '../../maestros/master-data.service';
import { SelectOption } from '../../../shared';
import {
  IngredientLine,
  MEALS,
  MealKey,
  MealSummary,
  RequestDetails,
  RequisitionReport,
  RequisitionStatusAction,
} from '../models/requisicion.model';
import { buildRequisitionReport } from '../utils/requisition-report';
import { RequisicionHttpRepository } from './requisicion-http.repository';

function today(): string {
  const date = new Date();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${date.getFullYear()}-${month}-${day}`;
}

export function emptyLine(id: number): IngredientLine {
  return {
    id,
    productId: null,
    code: '',
    description: '',
    unit: '',
    price: null,
    quantities: { desayuno: null, almuerzo: null, cena: null },
  };
}

const ACTION_DONE: Record<RequisitionStatusAction, string> = {
  aprobar: 'aprobada',
  despachar: 'despachada',
  anular: 'anulada',
};

@Injectable({ providedIn: 'root' })
export class RequisicionFacade {
  private readonly repository = inject(RequisicionHttpRepository);
  private readonly data = inject(MasterDataService);
  private readonly productSearch = this.data.createProductSearch?.() ?? {
    searching: signal(false).asReadonly(),
    search: () => {},
  };

  readonly meals = MEALS;
  readonly operations = computed(() => this.data.list('operaciones')());
  readonly warehouses = this.data.list('almacenes');
  readonly products = this.data.list('productos');
  readonly productSearching = this.productSearch.searching;
  readonly mealTypes = this.data.list('tiposComida');

  readonly operationOptions = computed<SelectOption<number>[]>(() =>
    this.operations().map((op) => ({
      value: op['id'] as number,
      label: `${op['codigo']} - ${op['nombre']}`,
    })),
  );

  readonly warehouseOptions = computed<SelectOption<number>[]>(() =>
    this.warehouses().map((w) => ({
      value: w['id'] as number,
      label: String(w['nombre']),
    })),
  );

  readonly requisitionTypeOptions: SelectOption<number>[] = [
    { value: 1, label: 'Ordinaria' },
    { value: 2, label: 'Especial' },
  ];

  readonly productOptions = computed<SelectOption<number>[]>(() =>
    this.products().map((p) => ({
      value: p['id'] as number,
      label: `${p['codigo']} - ${p['nombre']}`,
    })),
  );

  readonly requisitions = signal<Row[]>([]);
  readonly requisitionReport = signal<RequisitionReport | null>(null);
  readonly detailError = signal('');
  readonly pageError = signal('');
  readonly details = signal<RequestDetails>({
    requestDate: today(),
    productionDate: today(),
    operationId: null,
    warehouseId: null,
    requisitionType: 1,
    servings: { desayuno: 180, almuerzo: 180, cena: 180 },
  });
  readonly lines = signal<IngredientLine[]>([emptyLine(1)]);
  readonly submitted = signal(false);
  readonly formOpen = signal(false);
  readonly saving = signal(false);
  readonly successMessage = signal('');

  readonly summaries = computed<MealSummary[]>(() => {
    const { servings: allServings, operationId, productionDate } = this.details();
    return MEALS.map(({ key, label }) => {
      const servings = allServings[key];
      const budget = this.data.presupuestoVigente(operationId, key.toUpperCase(), productionDate);
      const operationalTotal = this.lines().reduce((total, line) => total + this.lineCost(line, key), 0);
      const operationalPerServing = servings > 0 ? operationalTotal / servings : 0;
      return {
        key,
        label,
        servings,
        budgetPerServing: budget,
        budgetTotal: budget === null ? null : budget * servings,
        operationalTotal,
        operationalPerServing,
        exceedsBudget: servings > 0 && budget !== null && operationalPerServing > budget,
        missingBudget: servings > 0 && budget === null,
      };
    });
  });

  readonly totalCost = computed(() =>
    this.summaries().reduce((total, summary) => total + summary.operationalTotal, 0),
  );

  readonly validationErrors = computed(() => {
    const errors: string[] = [];
    const details = this.details();
    const lines = this.lines();
    const activeMeals = MEALS.filter(({ key }) => details.servings[key] > 0);

    if (!details.requestDate) errors.push('Ingresa la fecha de solicitud.');
    if (!details.productionDate) errors.push('Ingresa la fecha de producción.');
    if (details.operationId === null) errors.push('Selecciona la operación o campamento.');
    if (details.warehouseId === null) errors.push('Selecciona el almacén.');
    if (details.requisitionType === null) errors.push('Selecciona el tipo de requisición.');
    if (activeMeals.length === 0) errors.push('Indica raciones para al menos una comida.');

    for (const { key, label } of MEALS) {
      const servings = details.servings[key];
      if (!Number.isInteger(servings) || servings < 0) {
        errors.push(`Las raciones de ${label.toLowerCase()} deben ser un entero igual o mayor que cero.`);
      }
      if (servings === 0 && lines.some((line) => (line.quantities[key] ?? 0) > 0)) {
        errors.push(`Indica raciones para ${label.toLowerCase()} o elimina las cantidades de insumos de esa comida.`);
      }
      if (servings > 0 && !this.mealTypeId(key)) {
        errors.push(`No se encontró el tipo de comida "${label}" en el catálogo del backend.`);
      }
    }

    const usedLines = lines.filter(
      (line) => line.productId !== null || MEALS.some(({ key }) => line.quantities[key] !== null),
    );

    for (const line of usedLines) {
      if (line.productId === null) errors.push('Selecciona un producto para cada detalle ingresado.');
      if (line.price === null || !Number.isFinite(line.price) || line.price <= 0) {
        errors.push('El producto seleccionado no tiene un costo unitario válido.');
      }
      if (MEALS.some(({ key }) => (line.quantities[key] ?? 0) < 0)) {
        errors.push('Las cantidades de insumos no pueden ser negativas.');
      }
    }

    for (const { key, label } of activeMeals) {
      const hasPricedIngredient = lines.some(
        (line) =>
          line.productId !== null &&
          line.price !== null &&
          line.price > 0 &&
          (line.quantities[key] ?? 0) > 0,
      );
      if (!hasPricedIngredient) {
        errors.push(`Agrega al menos un producto con cantidad y costo para ${label.toLowerCase()}.`);
      }
      const summary = this.summaries().find((meal) => meal.key === key);
      if (summary?.missingBudget) {
        errors.push(`${label}: no hay presupuesto por ración vigente para esa operación y fecha de producción.`);
      }
      if (summary?.exceedsBudget && summary.budgetPerServing !== null) {
        errors.push(
          `${label}: el costo operativo (${this.currency(summary.operationalPerServing)} por ración) supera el presupuesto de ${this.currency(summary.budgetPerServing)}.`,
        );
      }
    }

    return errors;
  });

  loadInitialData(): void {
    this.loadMasters();
    this.repository.list({ page: 1, pageSize: 100 }).subscribe({
      next: (requisitions) => this.requisitions.set(apiRecords(requisitions, 'requisiciones')),
      error: (error: unknown) => this.pageError.set(apiErrorMessage(error)),
    });
  }

  loadMasters(): void {
    this.data.loadAll().subscribe({
      error: (error: unknown) => this.pageError.set(apiErrorMessage(error)),
    });
  }

  onProductSearch(query: string): void {
    this.productSearch.search(query);
  }

  onOperationChange(id: number | null): void {
    this.successMessage.set('');
    this.details.update((current) => ({ ...current, operationId: id }));
  }

  onWarehouseChange(id: number | null): void {
    this.successMessage.set('');
    this.details.update((current) => ({ ...current, warehouseId: id }));
  }

  onRequisitionTypeChange(type: number | null): void {
    this.successMessage.set('');
    this.details.update((current) => ({ ...current, requisitionType: type }));
  }

  onRequestDateChange(date: string | null): void {
    this.successMessage.set('');
    this.details.update((current) => ({ ...current, requestDate: date ?? '' }));
  }

  onProductionDateChange(date: string | null): void {
    this.successMessage.set('');
    this.details.update((current) => ({ ...current, productionDate: date ?? '' }));
  }

  onLineProductSelect(id: number, productId: number | null): void {
    const product = this.products().find((item) => item['id'] === productId);
    this.successMessage.set('');
    this.lines.update((current) =>
      current.map((line) =>
        line.id !== id
          ? line
          : {
              ...line,
              productId: product ? Number(product['id']) : null,
              code: String(product?.['codigo'] ?? ''),
              description: String(product?.['nombre'] ?? ''),
              unit: this.unitName(product?.['unidadMedidaId']),
              price: typeof product?.['precio'] === 'number' ? product['precio'] : null,
            },
      ),
    );
  }

  updateServings(meal: MealKey, value: number | null): void {
    this.successMessage.set('');
    this.details.update((current) => ({
      ...current,
      servings: { ...current.servings, [meal]: value ?? 0 },
    }));
  }

  updateLineAmount(id: number, meal: MealKey, value: number | null): void {
    this.successMessage.set('');
    this.lines.update((current) =>
      current.map((line) =>
        line.id === id ? { ...line, quantities: { ...line.quantities, [meal]: value } } : line,
      ),
    );
  }

  addLine(): void {
    const nextId = Math.max(0, ...this.lines().map((line) => line.id)) + 1;
    this.lines.update((current) => [...current, emptyLine(nextId)]);
  }

  removeLine(id: number): void {
    this.lines.update((current) => current.filter((line) => line.id !== id));
  }

  lineCost(line: IngredientLine, meal: MealKey): number {
    return (line.price ?? 0) * (line.quantities[meal] ?? 0);
  }

  lineQuantity(line: IngredientLine): number {
    return MEALS.reduce((total, { key }) => total + (line.quantities[key] ?? 0), 0);
  }

  lineTotal(line: IngredientLine): number {
    return MEALS.reduce((total, { key }) => total + this.lineCost(line, key), 0);
  }

  openForm(): void {
    this.successMessage.set('');
    this.pageError.set('');
    this.loadMasters();
    this.formOpen.set(true);
  }

  closeForm(): void {
    this.formOpen.set(false);
    this.pageError.set('');
  }

  save(): void {
    this.submitted.set(true);
    this.successMessage.set('');
    this.pageError.set('');
    if (this.validationErrors().length) return;

    this.saving.set(true);
    this.repository
      .create(this.requestBody())
      .pipe(
        tap(() => {
          this.successMessage.set('La requisición de insumos se registró correctamente.');
          this.resetForm();
          this.formOpen.set(false);
        }),
        switchMap(() => this.repository.list({ page: 1, pageSize: 100 })),
        map((response) => apiRecords(response, 'requisiciones')),
        finalize(() => this.saving.set(false)),
      )
      .subscribe({
        next: (items) => this.requisitions.set(items),
        error: (error: unknown) => this.pageError.set(apiErrorMessage(error)),
      });
  }

  runStatusChange(id: number, action: RequisitionStatusAction): void {
    this.pageError.set('');
    this.successMessage.set('');
    this.repository
      .changeStatus(id, action)
      .pipe(
        switchMap(() => this.repository.list({ page: 1, pageSize: 100 })),
        map((response) => apiRecords(response, 'requisiciones')),
      )
      .subscribe({
        next: (items) => {
          this.requisitions.set(items);
          this.successMessage.set(`Requisición N.º ${id}: ${ACTION_DONE[action]}.`);
        },
        error: (error: unknown) => this.pageError.set(apiErrorMessage(error)),
      });
  }

  fetchRequisitionReport(id: number, onReady: (report: RequisitionReport) => void): void {
    this.detailError.set('');
    this.repository.getById(id).subscribe({
      next: (detail) => {
        const report = buildRequisitionReport(detail);
        if (!report) {
          this.detailError.set('La respuesta de la requisición no es válida.');
          return;
        }
        this.requisitionReport.set(report);
        onReady(report);
      },
      error: (error: unknown) => this.detailError.set(apiErrorMessage(error)),
    });
  }

  currency(value: number): string {
    return `S/ ${value.toFixed(2)}`;
  }

  private requestBody(): Record<string, unknown> {
    const details = this.details();
    return {
      tipo: details.requisitionType,
      operacionId: details.operationId,
      fechaSolicitud: details.requestDate,
      fechaProduccion: details.productionDate,
      almacenId: details.warehouseId,
      motivoEspecial: null,
      comidas: MEALS.filter(({ key }) => details.servings[key] > 0).map(({ key }) => ({
        tipoComidaId: this.mealTypeId(key),
        raciones: details.servings[key],
      })),
      detalles: this.lines()
        .filter(
          (line) =>
            line.productId !== null &&
            MEALS.some(({ key }) => (line.quantities[key] ?? 0) > 0),
        )
        .map((line) => ({
          productoId: line.productId,
          cantidadDesayuno: line.quantities.desayuno ?? 0,
          cantidadAlmuerzo: line.quantities.almuerzo ?? 0,
          cantidadCena: line.quantities.cena ?? 0,
          cantidadEspecial: 0,
        })),
    };
  }

  private mealTypeId(meal: MealKey): number | null {
    const type = this.mealTypes().find((item) => matchesMeal(item, meal));
    return type ? Number(type['id']) : null;
  }

  private unitName(id: unknown): string {
    const unit = this.data.list('unidadesMedida')().find((item) => item['id'] === id);
    return unit ? String(unit['codigoComercial'] ?? unit['codigo'] ?? unit['nombre'] ?? '') : '';
  }

  private resetForm(): void {
    this.details.set({
      requestDate: today(),
      productionDate: today(),
      operationId: null,
      warehouseId: null,
      requisitionType: 1,
      servings: { desayuno: 0, almuerzo: 0, cena: 0 },
    });
    this.lines.set([emptyLine(1)]);
    this.submitted.set(false);
  }
}
