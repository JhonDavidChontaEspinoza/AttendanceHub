import { ChangeDetectionStrategy, Component, OnInit, inject } from '@angular/core';
import { TipoComidaTable } from '../../components/tipo-comida-table/tipo-comida-table';
import { TipoComidaFacade } from '../../data-access/tipo-comida.facade';

@Component({
  selector: 'app-tipo-comida-list-page',
  imports: [TipoComidaTable],
  providers: [TipoComidaFacade],
  templateUrl: './tipo-comida-list-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TipoComidaListPage implements OnInit {
  protected readonly facade = inject(TipoComidaFacade);

  ngOnInit(): void {
    this.facade.loadAll();
  }
}
