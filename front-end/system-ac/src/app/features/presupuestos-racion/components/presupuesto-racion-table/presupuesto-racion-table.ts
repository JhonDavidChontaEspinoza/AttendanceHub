import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { formatDate } from '../../../../core/date-format';
import { PresupuestoRacion } from '../../models/presupuesto-racion.model';

@Component({
  selector: 'app-presupuesto-racion-table',
  templateUrl: './presupuesto-racion-table.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PresupuestoRacionTable {
  readonly presupuestos = input.required<PresupuestoRacion[]>();
  readonly canEdit = input<boolean>(false);
  readonly canDelete = input<boolean>(false);

  readonly editRequested = output<PresupuestoRacion>();
  readonly deleteRequested = output<PresupuestoRacion>();

  protected format(date: string | null | undefined): string {
    return formatDate(date ?? undefined);
  }
}
