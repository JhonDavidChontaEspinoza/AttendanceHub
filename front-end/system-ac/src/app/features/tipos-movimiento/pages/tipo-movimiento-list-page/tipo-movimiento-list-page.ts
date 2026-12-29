import { ChangeDetectionStrategy, Component, OnInit, inject } from '@angular/core';
import { TipoMovimientoTable } from '../../components/tipo-movimiento-table/tipo-movimiento-table';
import { TipoMovimientoFacade } from '../../data-access/tipo-movimiento.facade';

@Component({
  selector: 'app-tipo-movimiento-list-page',
  imports: [TipoMovimientoTable],
  providers: [TipoMovimientoFacade],
  templateUrl: './tipo-movimiento-list-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TipoMovimientoListPage implements OnInit {
  protected readonly facade = inject(TipoMovimientoFacade);

  ngOnInit(): void {
    this.facade.loadAll();
  }
}
