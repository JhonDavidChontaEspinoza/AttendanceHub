import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { TipoMovimiento } from '../../models/tipo-movimiento.model';

const NATURALEZA_LABELS: Record<string, string> = {
  ENTRADA: 'Entrada',
  SALIDA: 'Salida',
  NEUTRO: 'Neutro',
};

@Component({
  selector: 'app-tipo-movimiento-table',
  templateUrl: './tipo-movimiento-table.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TipoMovimientoTable {
  readonly tiposMovimiento = input.required<TipoMovimiento[]>();

  protected formatNaturaleza(naturaleza: string): string {
    return NATURALEZA_LABELS[naturaleza.toUpperCase()] ?? naturaleza;
  }
}
