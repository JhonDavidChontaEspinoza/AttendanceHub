import { Routes } from '@angular/router';

export const STOCK_VALORIZADO_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/stock-valorizado-page/stock-valorizado-page').then(
        (m) => m.StockValorizadoPage
      ),
  },
];
