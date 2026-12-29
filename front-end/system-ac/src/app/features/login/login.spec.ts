import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import {
  provideLucideIcons,
  LucideUser,
  LucideLock,
  LucideEye,
  LucideEyeOff,
  LucideArrowRight,
} from '@lucide/angular';
import { Login } from './login';

describe('Login Component', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Login],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideRouter([]),
        provideLucideIcons(
          LucideUser,
          LucideLock,
          LucideEye,
          LucideEyeOff,
          LucideArrowRight,
        ),
      ],
    }).compileComponents();
  });

  it('renders the login fields with icons and floating labels', () => {
    const fixture = TestBed.createComponent(Login);
    fixture.detectChanges();
    const el: HTMLElement = fixture.nativeElement;

    expect(el.querySelector('h1')?.textContent).toContain('Iniciar sesión');
    expect(el.querySelector('input#username')).toBeTruthy();
    expect(el.querySelector('input#password')).toBeTruthy();
    expect(el.querySelector('label[for="username"]')?.textContent).toContain('Nombre de usuario o correo electrónico');
    expect(el.querySelector('label[for="password"]')?.textContent).toContain('Contraseña');
    expect(el.querySelector('button[type="submit"]')?.textContent).toContain('Iniciar sesión');
  });

  it('toggles password visibility between password and text', () => {
    const fixture = TestBed.createComponent(Login);
    fixture.detectChanges();
    const el: HTMLElement = fixture.nativeElement;
    const passwordInput = el.querySelector<HTMLInputElement>('input#password')!;
    const toggleBtn = el.querySelector<HTMLButtonElement>('button[aria-label="Ver contraseña"]')!;

    expect(passwordInput.type).toBe('password');
    toggleBtn.click();
    fixture.detectChanges();

    expect(passwordInput.type).toBe('text');
    expect(el.querySelector('button[aria-label="Ocultar contraseña"]')).toBeTruthy();
  });
});
