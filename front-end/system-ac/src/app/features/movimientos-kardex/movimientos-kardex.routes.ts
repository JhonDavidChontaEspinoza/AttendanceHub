import { Routes } from '@angular/router';

export const MOVIMIENTOS_KARDEX_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/movimientos-kardex-page/movimientos-kardex-page').then(
        (m) => m.MovimientosKardexPage,
      ),
  },
];
