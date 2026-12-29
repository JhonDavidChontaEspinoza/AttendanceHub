import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { Almacen } from '../../models/almacen.model';

@Component({
  selector: 'app-almacen-table',
  templateUrl: './almacen-table.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AlmacenTable {
  readonly almacenes = input.required<Almacen[]>();
  readonly canEdit = input<boolean>(false);
  readonly canDelete = input<boolean>(false);

  readonly editRequested = output<Almacen>();
  readonly deleteRequested = output<Almacen>();
}
