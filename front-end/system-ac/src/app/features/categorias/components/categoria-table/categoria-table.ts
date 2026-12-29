import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { Categoria } from '../../models/categoria.model';

@Component({
  selector: 'app-categoria-table',
  templateUrl: './categoria-table.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CategoriaTable {
  readonly categorias = input.required<Categoria[]>();
  readonly canEdit = input<boolean>(false);
  readonly canDelete = input<boolean>(false);

  readonly editRequested = output<Categoria>();
  readonly deleteRequested = output<Categoria>();
}
