import { Routes } from '@angular/router';

export const TIPOS_COMIDA_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/tipo-comida-list-page/tipo-comida-list-page').then(
        (m) => m.TipoComidaListPage
      ),
  },
];
