import { Routes } from '@angular/router';

export const TIPOS_MOVIMIENTO_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/tipo-movimiento-list-page/tipo-movimiento-list-page').then(
        (m) => m.TipoMovimientoListPage
      ),
  },
];
