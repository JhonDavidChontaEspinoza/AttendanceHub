import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { LUCIDE_ICONS, LucideDynamicIcon } from '@lucide/angular';
import { AuthService } from '../core/auth.service';
import { NavService } from './nav.service';

const DESKTOP_QUERY = '(min-width: 64rem)';

@Component({
  selector: 'app-shell',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, LucideDynamicIcon],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './shell.html',
})
export class Shell {
  protected readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly lucideIcons = inject(LUCIDE_ICONS, { optional: true });

  protected readonly appName = 'system-ac';
  protected readonly navItems = inject(NavService).items;
  protected readonly showTerminalFallback = computed(
    () =>
      this.auth.canAccessRoute('/asistencia/terminal') &&
      !this.auth.allowedRoutes().includes('/asistencia/terminal')
  );
  protected readonly showEmpleadosFallback = computed(
    () =>
      this.auth.canAccessRoute('/maestros/empleados') &&
      !this.auth.allowedRoutes().includes('/maestros/empleados')
  );
  protected readonly sidebarOpen = signal(window.matchMedia(DESKTOP_QUERY).matches);
  private readonly expanded = signal<ReadonlySet<string>>(new Set());

  protected hasIcon(icon?: string): boolean {
    return Boolean(icon && this.lucideIcons && icon in this.lucideIcons);
  }

  protected toggleSidebar(): void {
    this.sidebarOpen.update((open) => !open);
  }

  protected closeOnMobile(): void {
    if (!window.matchMedia(DESKTOP_QUERY).matches) {
      this.sidebarOpen.set(false);
    }
  }

  protected isExpanded(label: string): boolean {
    return this.expanded().has(label);
  }

  protected toggleGroup(label: string): void {
    this.expanded.update((current) => {
      const next = new Set(current);
      if (!next.delete(label)) {
        next.add(label);
      }
      return next;
    });
  }

  protected logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
