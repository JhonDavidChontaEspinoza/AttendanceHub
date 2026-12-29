import { Routes } from '@angular/router';
import { authGuard, canAccessRoute, defaultRouteGuard, guestGuard } from './core/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () => import('./features/login/login').then((m) => m.Login),
  },
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./layout/shell').then((m) => m.Shell),
    children: [
      {
        path: '',
        pathMatch: 'full',
        canActivate: [defaultRouteGuard],
        loadComponent: () =>
          import('./features/status-pages/no-encontrado/no-encontrado').then(
            (m) => m.NoEncontradoPage
          ),
      },
      {
        path: 'dashboard',
        canActivate: [canAccessRoute],
        loadComponent: () => import('./features/dashboard/dashboard').then((m) => m.Dashboard),
      },
      {
        path: 'asistencia/terminal',
        canActivate: [canAccessRoute],
        loadChildren: () =>
          import('./features/terminal-asistencia/terminal-asistencia.routes').then(
            (m) => m.TERMINAL_ASISTENCIA_ROUTES
          ),
      },
      {
        path: 'inventario/almacenes',
        canActivate: [canAccessRoute],
        loadChildren: () =>
          import('./features/almacenes/almacenes.routes').then((m) => m.ALMACENES_ROUTES),
      },
      {
        path: 'inventario/categorias',
        canActivate: [canAccessRoute],
        loadChildren: () =>
          import('./features/categorias/categorias.routes').then((m) => m.CATEGORIAS_ROUTES),
      },
      {
        path: 'inventario/productos',
        canActivate: [canAccessRoute],
        loadChildren: () =>
          import('./features/productos/productos.routes').then((m) => m.PRODUCTOS_ROUTES),
      },
      {
        path: 'inventario/requisicion-insumos',
        canActivate: [canAccessRoute],
        loadChildren: () =>
          import('./features/requisiciones/requisiciones.routes').then(
            (m) => m.REQUISICIONES_ROUTES
          ),
      },
      {
        path: 'inventario/operaciones',
        canActivate: [canAccessRoute],
        loadChildren: () =>
          import('./features/movimientos-kardex/movimientos-kardex.routes').then(
            (m) => m.MOVIMIENTOS_KARDEX_ROUTES
          ),
      },
      {
        path: 'inventario/stock-valorizado',
        canActivate: [canAccessRoute],
        loadChildren: () =>
          import('./features/stock-valorizado/stock-valorizado.routes').then(
            (m) => m.STOCK_VALORIZADO_ROUTES
          ),
      },
      {
        path: 'maestros/unidades-medida',
        canActivate: [canAccessRoute],
        loadChildren: () =>
          import('./features/unidades-medida/unidades-medida.routes').then(
            (m) => m.UNIDADES_MEDIDA_ROUTES
          ),
      },
      {
        path: 'maestros/operaciones',
        canActivate: [canAccessRoute],
        loadChildren: () =>
          import('./features/operaciones/operaciones.routes').then((m) => m.OPERACIONES_ROUTES),
      },
      {
        path: 'maestros/tipos-comida',
        canActivate: [canAccessRoute],
        loadChildren: () =>
          import('./features/tipos-comida/tipos-comida.routes').then((m) => m.TIPOS_COMIDA_ROUTES),
      },
      {
        path: 'maestros/tipos-movimiento',
        canActivate: [canAccessRoute],
        loadChildren: () =>
          import('./features/tipos-movimiento/tipos-movimiento.routes').then(
            (m) => m.TIPOS_MOVIMIENTO_ROUTES
          ),
      },
      {
        path: 'maestros/presupuestos-racion',
        canActivate: [canAccessRoute],
        loadChildren: () =>
          import('./features/presupuestos-racion/presupuestos-racion.routes').then(
            (m) => m.PRESUPUESTOS_RACION_ROUTES
          ),
      },
      {
        path: 'maestros/empleados',
        canActivate: [canAccessRoute],
        loadChildren: () =>
          import('./features/empleados/empleados.routes').then((m) => m.EMPLEADOS_ROUTES),
      },
      {
        path: 'administracion/usuarios',
        canActivate: [canAccessRoute],
        loadChildren: () =>
          import('./features/usuarios/usuarios.routes').then((m) => m.USUARIOS_ROUTES),
      },
      {
        path: 'administracion/roles',
        canActivate: [canAccessRoute],
        loadChildren: () =>
          import('./features/roles/roles.routes').then((m) => m.ROLES_ROUTES),
      },
      {
        path: 'administracion/permisos',
        canActivate: [canAccessRoute],
        loadChildren: () =>
          import('./features/permisos/permisos.routes').then((m) => m.PERMISOS_ROUTES),
      },
      {
        path: 'acceso-denegado',
        loadComponent: () =>
          import('./features/status-pages/acceso-denegado/acceso-denegado').then(
            (m) => m.AccesoDenegadoPage
          ),
      },
      {
        path: '**',
        loadComponent: () =>
          import('./features/status-pages/no-encontrado/no-encontrado').then(
            (m) => m.NoEncontradoPage
          ),
      },
    ],
  },
];
