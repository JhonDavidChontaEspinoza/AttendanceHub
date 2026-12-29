import { Routes } from '@angular/router';

export const OPERACIONES_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/operacion-list-page/operacion-list-page').then((m) => m.OperacionListPage),
  },
];
