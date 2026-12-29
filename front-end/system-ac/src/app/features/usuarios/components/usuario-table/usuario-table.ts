import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { Usuario } from '../../models/usuario.model';

@Component({
  selector: 'app-usuario-table',
  templateUrl: './usuario-table.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class UsuarioTable {
  readonly usuarios = input.required<Usuario[]>();
  readonly loading = input(false);
  readonly canEdit = input(true);
  readonly canDelete = input(true);

  readonly editRequested = output<Usuario>();
  readonly deleteRequested = output<Usuario>();
}
