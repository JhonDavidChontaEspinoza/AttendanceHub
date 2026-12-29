import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { UnidadMedida } from '../../models/unidad-medida.model';

@Component({
  selector: 'app-unidad-medida-table',
  templateUrl: './unidad-medida-table.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class UnidadMedidaTable {
  readonly unidades = input.required<UnidadMedida[]>();
  readonly canEdit = input<boolean>(false);
  readonly canDelete = input<boolean>(false);

  readonly editRequested = output<UnidadMedida>();
  readonly deleteRequested = output<UnidadMedida>();
}
