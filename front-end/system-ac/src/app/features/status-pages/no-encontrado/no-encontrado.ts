import { Location } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { LucideDynamicIcon } from '@lucide/angular';
import { AuthService } from '../../../core/auth.service';

@Component({
  selector: 'app-no-encontrado',
  imports: [LucideDynamicIcon],
  templateUrl: './no-encontrado.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class NoEncontradoPage {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly location = inject(Location);

  protected goHome(): void {
    this.router.navigateByUrl(this.auth.defaultRoute());
  }

  protected goBack(): void {
    this.location.back();
  }
}
