import { Routes } from '@angular/router';

export const CATEGORIAS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/categoria-list-page/categoria-list-page').then((m) => m.CategoriaListPage),
  },
];
