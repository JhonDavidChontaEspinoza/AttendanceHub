import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { ColumnDef, injectTable, tableFeatures } from '@tanstack/angular-table';
import { formatDate } from '../../../../core/date-format';
import { RequisitionStatusAction, Row } from '../../models/requisicion.model';

const requisitionFeatures = tableFeatures({});

const REQUISITION_COLUMNS: ColumnDef<typeof requisitionFeatures, Row>[] = [
  { id: 'id', header: 'N.º', accessorFn: (row) => row['id'] ?? row['Id'] },
  { id: 'tipo', header: 'Tipo', accessorFn: (row) => row['tipo'] },
  { id: 'estado', header: 'Estado', accessorFn: (row) => row['estado'] },
  { id: 'fechaSolicitud', header: 'Fecha solicitud', accessorFn: (row) => row['fechaSolicitud'] },
  { id: 'fechaProduccion', header: 'Fecha producción', accessorFn: (row) => row['fechaProduccion'] },
  { id: 'operacion', header: 'Operación', accessorFn: (row) => row['operacion'] },
  { id: 'aprobadoPor', header: 'Aprobado por', accessorFn: (row) => row['aprobadoPor'] },
  { id: 'despachadoPor', header: 'Despachado por', accessorFn: (row) => row['despachadoPor'] },
  { id: 'acciones', header: 'Acciones' },
];

const DATE_COLUMNS = new Set(['fechaSolicitud', 'fechaProduccion']);
const STATE_LABELS: Record<number, string> = { 1: 'Borrador', 2: 'Aprobada', 3: 'Despachada', 4: 'Anulada' };
const TYPE_LABELS: Record<number, string> = { 1: 'Ordinaria', 2: 'Especial' };
const ROW_CLASSES: Record<number, string> = {
  1: 'row-borrador',
  2: 'row-aprobada',
  3: 'row-despachada',
  4: 'row-anulada',
};

@Component({
  selector: 'app-requisicion-table',
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './requisicion-table.html',
})
export class RequisicionTable {
  readonly requisitions = input.required<Row[]>();
  readonly viewRequested = output<Row>();
  readonly statusActionRequested = output<{ row: Row; action: RequisitionStatusAction }>();

  protected readonly requisitionTable = injectTable(() => ({
    features: requisitionFeatures,
    columns: REQUISITION_COLUMNS,
    data: this.requisitions(),
  }));

  protected rowClass(row: Row): string {
    return ROW_CLASSES[Number(row['estado'])] ?? '';
  }

  protected canDo(row: Row, action: RequisitionStatusAction): boolean {
    const state = Number(row['estado']);
    if (action === 'aprobar') return state === 1;
    if (action === 'despachar') return state === 2;
    return state === 1;
  }

  protected cellText(columnId: string, value: unknown): string {
    if (value === null || value === undefined || value === '') return '—';
    if (columnId === 'estado') return STATE_LABELS[Number(value)] ?? String(value);
    if (columnId === 'tipo') return TYPE_LABELS[Number(value)] ?? String(value);
    return DATE_COLUMNS.has(columnId) ? formatDate(value) : String(value);
  }
}
