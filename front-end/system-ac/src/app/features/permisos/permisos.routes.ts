import { Routes } from '@angular/router';

export const PERMISOS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/permiso-matrix-page/permiso-matrix-page').then(
        (m) => m.PermisoMatrixPage
      ),
  },
];
