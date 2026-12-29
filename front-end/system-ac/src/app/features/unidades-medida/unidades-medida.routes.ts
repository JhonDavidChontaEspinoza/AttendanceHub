import { Routes } from '@angular/router';

export const UNIDADES_MEDIDA_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/unidad-medida-list-page/unidad-medida-list-page').then(
        (m) => m.UnidadMedidaListPage
      ),
  },
];
