import { Routes } from '@angular/router';

export const ROLES_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/rol-list-page/rol-list-page').then((m) => m.RolListPage),
  },
];
