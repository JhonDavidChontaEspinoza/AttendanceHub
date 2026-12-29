import { Routes } from '@angular/router';

export const TERMINAL_ASISTENCIA_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./pages/terminal-asistencia-page/terminal-asistencia-page').then(
        (m) => m.TerminalAsistenciaPage
      ),
  },
];
