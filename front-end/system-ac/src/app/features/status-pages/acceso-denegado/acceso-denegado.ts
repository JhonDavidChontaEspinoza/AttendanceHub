import { Location } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { Router } from '@angular/router';
import { LucideDynamicIcon } from '@lucide/angular';
import { AuthService } from '../../../core/auth.service';

@Component({
  selector: 'app-acceso-denegado',
  imports: [LucideDynamicIcon],
  templateUrl: './acceso-denegado.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AccesoDenegadoPage {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly location = inject(Location);

  protected readonly hasAllowedRoutes = computed(() => this.auth.allowedRoutes().length > 0);

  protected goHome(): void {
    const target = this.auth.defaultRoute();
    if (target !== '/acceso-denegado') {
      this.router.navigateByUrl(target);
    }
  }

  protected goBack(): void {
    this.location.back();
  }

  protected logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}
