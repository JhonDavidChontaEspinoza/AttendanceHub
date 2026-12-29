import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { describe, expect, it, vi } from 'vitest';
import { TipoComidaHttpRepository } from '../../data-access/tipo-comida-http.repository';
import { TipoComidaListPage } from './tipo-comida-list-page';

describe('TipoComidaListPage', () => {
  it('renderiza la tabla de tipos de comida de solo lectura', () => {
    const repoMock = {
      getAll: vi.fn(() =>
        of([
          { id: 1, codigo: 'DESAYUNO', nombre: 'Desayuno' },
          { id: 2, codigo: 'ALMUERZO', nombre: 'Almuerzo' },
        ])
      ),
    };

    TestBed.configureTestingModule({
      imports: [TipoComidaListPage],
      providers: [{ provide: TipoComidaHttpRepository, useValue: repoMock }],
    });

    const fixture = TestBed.createComponent(TipoComidaListPage);
    fixture.detectChanges();

    const text = (fixture.nativeElement as HTMLElement).textContent ?? '';
    expect(text).toContain('Tipos de comida');
    expect(text).toContain('Desayuno');
    expect(text).toContain('ALMUERZO');
  });
});
