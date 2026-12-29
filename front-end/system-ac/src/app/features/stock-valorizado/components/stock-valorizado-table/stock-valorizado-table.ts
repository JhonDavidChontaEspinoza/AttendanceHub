import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { StockValorizadoItem } from '../../models/stock-valorizado.model';

@Component({
  selector: 'app-stock-valorizado-table',
  imports: [CommonModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="table-wrap rounded-md border border-neutral-300 bg-white shadow-xs">
      <table class="table w-full border-collapse">
        <thead>
          <tr class="border-b border-neutral-300 bg-neutral-800 text-white">
            <th class="w-12 p-3 text-center text-xs font-semibold uppercase tracking-wider text-neutral-200">
              N°
            </th>
            <th class="p-3 text-left text-xs font-semibold uppercase tracking-wider text-neutral-200">
              CODIGO
            </th>
            <th class="p-3 text-left text-xs font-semibold uppercase tracking-wider text-neutral-200">
              DESCRIPCIÓN
            </th>
            <th class="w-20 p-3 text-center text-xs font-semibold uppercase tracking-wider text-neutral-200">
              UDM
            </th>
            <th class="w-32 p-3 text-right text-xs font-semibold uppercase tracking-wider bg-danger-600 text-white">
              Stock Físico
            </th>
            <th class="w-32 p-3 text-right text-xs font-semibold uppercase tracking-wider text-neutral-200">
              COSTO
            </th>
            <th class="w-44 p-3 text-right text-xs font-semibold uppercase tracking-wider bg-amber-300 text-neutral-900">
              TOTAL COSTO VALORIZADO
            </th>
          </tr>
        </thead>
        <tbody class="divide-y divide-neutral-200">
          @for (item of items(); track item.productoId; let i = $index) {
            <tr class="hover:bg-neutral-50/80 transition-colors">
              <td class="p-3 text-center text-xs text-neutral-500 font-mono">
                {{ i + 1 }}
              </td>
              <td class="p-3 text-xs font-mono font-medium text-neutral-700">
                {{ item.codigo }}
              </td>
              <td class="p-3 text-xs font-medium text-neutral-900">
                {{ item.descripcion }}
              </td>
              <td class="p-3 text-center text-xs font-medium text-neutral-600">
                <span class="inline-block rounded-xs bg-neutral-100 px-2 py-0.5 text-neutral-700 font-semibold">
                  {{ item.udm }}
                </span>
              </td>
              <td class="p-3 text-right text-xs font-mono font-semibold text-neutral-900">
                {{ item.stockFisico | number: '1.2-2' }}
              </td>
              <td class="p-3 text-right text-xs font-mono text-neutral-700">
                S/ {{ item.costoUnitario | number: '1.2-2' }}
              </td>
              <td class="p-3 text-right text-xs font-mono font-bold text-neutral-900 bg-amber-50/40">
                S/ {{ item.totalCostoValorizado | number: '1.2-2' }}
              </td>
            </tr>
          } @empty {
            <tr>
              <td colspan="7" class="p-8 text-center text-sm text-neutral-500">
                No hay productos registrados con stock en este almacén.
              </td>
            </tr>
          }
        </tbody>
        @if (items().length > 0) {
          <tfoot>
            <tr class="border-t-2 border-neutral-400 bg-neutral-100 font-bold text-neutral-900">
              <td colspan="4" class="p-3 text-right text-xs uppercase tracking-wide">
                Total General
              </td>
              <td class="p-3 text-right text-xs font-mono">
                {{ totalStockCalculated() | number: '1.2-2' }}
              </td>
              <td class="p-3 text-right text-xs font-mono text-neutral-500">—</td>
              <td class="p-3 text-right text-sm font-mono font-extrabold text-neutral-950 bg-amber-100">
                S/ {{ totalValorizadoCalculated() | number: '1.2-2' }}
              </td>
            </tr>
          </tfoot>
        }
      </table>
    </div>
  `,
})
export class StockValorizadoTable {
  readonly items = input.required<StockValorizadoItem[]>();

  protected readonly totalStockCalculated = computed(() =>
    this.items().reduce((acc, item) => acc + (item.stockFisico || 0), 0)
  );

  protected readonly totalValorizadoCalculated = computed(() =>
    this.items().reduce((acc, item) => acc + (item.totalCostoValorizado || 0), 0)
  );
}
