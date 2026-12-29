import { ChangeDetectionStrategy, Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { SelectComponent } from '../../../../shared';
import { StockValorizadoTable } from '../../components/stock-valorizado-table/stock-valorizado-table';
import { StockValorizadoFacade } from '../../data-access/stock-valorizado.facade';

@Component({
  selector: 'app-stock-valorizado-page',
  imports: [CommonModule, SelectComponent, StockValorizadoTable],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './stock-valorizado-page.html',
})
export class StockValorizadoPage implements OnInit {
  protected readonly facade = inject(StockValorizadoFacade);

  ngOnInit(): void {
    this.facade.load();
  }

  protected onSearchInput(event: Event): void {
    const target = event.target as HTMLInputElement;
    this.facade.setSearch(target.value);
  }
}
