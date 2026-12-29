import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import {
  LucideArrowLeft,
  LucideHouse,
  LucideSearchX,
  LucideShieldBan,
  provideLucideIcons,
} from '@lucide/angular';
import { AccesoDenegadoPage } from '../features/status-pages/acceso-denegado/acceso-denegado';
import { NoEncontradoPage } from '../features/status-pages/no-encontrado/no-encontrado';
import { authGuard, canAccessRoute } from './auth.guard';
import { AuthService } from './auth.service';

@Component({
  selector: 'app-dummy-login',
  template: '<p>Login Stub</p>',
})
class DummyLoginComponent {}

@Component({
  selector: 'app-dummy-allowed',
  template: '<p>Allowed Page</p>',
})
class DummyAllowedComponent {}

describe('Route Access & Status Pages (401, 403, 404)', () => {
  const authMock = {
    isAuthenticated: vi.fn(),
    canAccessRoute: vi.fn(),
    allowedRoutes: vi.fn(() => ['/dashboard']),
    defaultRoute: vi.fn(() => '/dashboard'),
    logout: vi.fn(),
  };

  beforeEach(async () => {
    vi.clearAllMocks();
    await TestBed.configureTestingModule({
      providers: [
        { provide: AuthService, useValue: authMock },
        provideLucideIcons(LucideShieldBan, LucideSearchX, LucideHouse, LucideArrowLeft),
        provideRouter([
          { path: 'login', component: DummyLoginComponent },
          {
            path: '',
            canActivate: [authGuard],
            children: [
              { path: 'inventario/almacenes', canActivate: [canAccessRoute], component: DummyAllowedComponent },
              { path: 'administracion/usuarios', canActivate: [canAccessRoute], component: DummyAllowedComponent },
              { path: 'acceso-denegado', component: AccesoDenegadoPage },
              { path: '**', component: NoEncontradoPage },
            ],
          },
        ]),
      ],
    }).compileComponents();
  });

  it('redirects unauthenticated users to /login (401)', async () => {
    authMock.isAuthenticated.mockReturnValue(false);
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/inventario/almacenes');

    expect(TestBed.inject(Router).url).toBe('/login');
    expect(harness.routeNativeElement?.textContent).toContain('Login Stub');
  });

  it('redirects authenticated users without route permission to /acceso-denegado (403)', async () => {
    authMock.isAuthenticated.mockReturnValue(true);
    authMock.canAccessRoute.mockReturnValue(false);
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/administracion/usuarios');

    expect(TestBed.inject(Router).url).toBe('/acceso-denegado');
    expect(harness.routeNativeElement?.textContent).toContain('Acceso denegado');
    expect(harness.routeNativeElement?.textContent).toContain('Error 403');
  });

  it('shows Not Found (404) when authenticated user navigates to a non-existent route', async () => {
    authMock.isAuthenticated.mockReturnValue(true);
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/ruta/que/no/existe');

    expect(harness.routeNativeElement?.textContent).toContain('Página no encontrada');
    expect(harness.routeNativeElement?.textContent).toContain('Error 404');
  });

  it('allows authenticated users with route permission through canAccessRoute guard', async () => {
    authMock.isAuthenticated.mockReturnValue(true);
    authMock.canAccessRoute.mockReturnValue(true);
    const harness = await RouterTestingHarness.create();
    await harness.navigateByUrl('/inventario/almacenes');

    expect(TestBed.inject(Router).url).toBe('/inventario/almacenes');
    expect(authMock.canAccessRoute).toHaveBeenCalledWith('/inventario/almacenes');
  });
});
