import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { TipoComida } from '../../models/tipo-comida.model';

@Component({
  selector: 'app-tipo-comida-table',
  templateUrl: './tipo-comida-table.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TipoComidaTable {
  readonly tiposComida = input.required<TipoComida[]>();
}
