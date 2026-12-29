import { Routes } from '@angular/router';

export const PRODUCTOS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/producto-list-page/producto-list-page').then((m) => m.ProductoListPage),
  },
];
