import { Routes } from '@angular/router';

export const PRESUPUESTOS_RACION_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/presupuesto-racion-list-page/presupuesto-racion-list-page').then(
        (m) => m.PresupuestoRacionListPage
      ),
  },
];
