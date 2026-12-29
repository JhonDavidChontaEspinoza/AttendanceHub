import { Routes } from '@angular/router';

export const ALMACENES_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/almacen-list-page/almacen-list-page').then((m) => m.AlmacenListPage),
  },
];
