import { Routes } from '@angular/router';

export const EMPLEADOS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/empleado-list-page/empleado-list-page').then((m) => m.EmpleadoListPage),
  },
];
