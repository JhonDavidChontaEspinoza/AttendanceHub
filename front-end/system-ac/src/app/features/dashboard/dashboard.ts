import { ChangeDetectionStrategy, Component, OnInit, computed, inject, signal } from '@angular/core';
import { forkJoin, map } from 'rxjs';
import { AuthService } from '../../core/auth.service';
import { apiErrorMessage, SystemApiService } from '../../core/system-api.service';
import { apiRecords, MasterDataService } from '../maestros/master-data.service';

@Component({
  selector: 'app-dashboard',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <h1 class="text-2xl!">Dashboard</h1>
    <p class="mt-1 text-sm text-neutral-500">Bienvenido, {{ auth.user() }}.</p>

    @if (error()) {
      <p class="mt-section rounded-lg border border-danger-500 bg-danger-50 p-4 text-sm text-danger-500" role="alert">
        {{ error() }}
      </p>
    }

    <div class="mt-section grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
      @for (stat of stats(); track stat.label) {
        <section class="card">
          <p class="text-sm text-neutral-500">{{ stat.label }}</p>
          <p class="mt-1 font-display text-3xl font-bold text-neutral-900">{{ stat.value }}</p>
        </section>
      }
    </div>
  `,
})
export class Dashboard implements OnInit {
  protected readonly auth = inject(AuthService);
  private readonly data = inject(MasterDataService);
  private readonly api = inject(SystemApiService);
  private readonly requisitionCount = signal(0);
  protected readonly error = signal('');

  protected readonly stats = computed(() => [
    { label: 'Almacenes', value: this.data.list('almacenes')().length },
    { label: 'Categorías', value: this.data.list('categorias')().length },
    { label: 'Productos', value: this.data.list('productos')().length },
    { label: 'Requisiciones cargadas', value: this.requisitionCount() },
  ]);

  ngOnInit(): void {
    forkJoin({
      masters: this.data.loadAll(),
      requisitions: this.api.listRequisitions({ page: 1, pageSize: 100 }).pipe(
        map((response) => apiRecords(response, 'requisiciones')),
      ),
    }).subscribe({
      next: ({ requisitions }) => this.requisitionCount.set(requisitions.length),
      error: (error: unknown) => this.error.set(apiErrorMessage(error)),
    });
  }
}
