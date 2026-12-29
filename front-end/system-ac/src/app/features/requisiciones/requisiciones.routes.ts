import { Routes } from '@angular/router';

export const REQUISICIONES_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/requisicion-list-page/requisicion-list-page').then((m) => m.RequisicionListPage),
  },
];
