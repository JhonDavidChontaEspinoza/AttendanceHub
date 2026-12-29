import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { Rol } from '../../models/rol.model';

@Component({
  selector: 'app-rol-table',
  templateUrl: './rol-table.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RolTable {
  readonly roles = input.required<Rol[]>();
  readonly loading = input(false);
  readonly canEdit = input(true);
  readonly canDelete = input(true);

  readonly editRequested = output<Rol>();
  readonly deleteRequested = output<Rol>();
}
