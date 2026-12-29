import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { Empleado, TIPO_DOCUMENTO_LABELS } from '../../models/empleado.model';

@Component({
  selector: 'app-empleado-table',
  templateUrl: './empleado-table.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EmpleadoTable {
  readonly empleados = input.required<Empleado[]>();
  readonly canEdit = input<boolean>(false);
  readonly canDelete = input<boolean>(false);

  readonly editRequested = output<Empleado>();
  readonly deleteRequested = output<Empleado>();

  protected docLabel(tipo: Empleado['tipoDocumento']): string {
    return TIPO_DOCUMENTO_LABELS[tipo] ?? 'Doc';
  }
}
