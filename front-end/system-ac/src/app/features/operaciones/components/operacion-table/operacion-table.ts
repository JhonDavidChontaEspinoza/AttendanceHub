import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { Operacion } from '../../models/operacion.model';

@Component({
  selector: 'app-operacion-table',
  templateUrl: './operacion-table.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class OperacionTable {
  readonly operaciones = input.required<Operacion[]>();
  readonly canEdit = input<boolean>(false);
  readonly canDelete = input<boolean>(false);

  readonly editRequested = output<Operacion>();
  readonly deleteRequested = output<Operacion>();
}
