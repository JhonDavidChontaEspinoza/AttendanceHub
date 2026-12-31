import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import {
  LucideCircleAlert,
  LucideCircleCheck,
  LucideClock,
  LucideCoffee,
  LucideFingerprint,
  LucideHistory,
  LucideLogIn,
  LucideLogOut,
  LucideMapPin,
  LucideMaximize2,
  LucideMinimize2,
  LucideShieldAlert,
  LucideTrash2,
  LucideUserCheck,
  LucideUtensils,
  LucideX,
  provideLucideIcons,
} from '@lucide/angular';
import { SYSTEM_API_BASE_URL } from '../../../../core/api.config';
import { TerminalAsistenciaPage } from './terminal-asistencia-page';

describe('TerminalAsistenciaPage', () => {
  let http: HttpTestingController;

  beforeEach(async () => {
    vi.useFakeTimers();

    await TestBed.configureTestingModule({
      imports: [TerminalAsistenciaPage],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        provideLucideIcons(
          LucideClock,
          LucideMapPin,
          LucideMaximize2,
          LucideMinimize2,
          LucideLogIn,
          LucideLogOut,
          LucideCoffee,
          LucideShieldAlert,
          LucideFingerprint,
          LucideHistory,
          LucideTrash2,
          LucideCircleCheck,
          LucideUserCheck,
          LucideUtensils,
          LucideCircleAlert,
          LucideX
        ),
      ],
    }).compileComponents();

    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    vi.useRealTimers();
    http.verify();
  });

  function flushInitialLoads(): void {
    http.expectOne((r) => r.url === `${SYSTEM_API_BASE_URL}/asistencia/terminal/estado`).flush({
      terminalId: 1,
      codigo: 'TERM-001',
      nombre: 'Terminal Principal',
      ubicacion: 'Sede Principal · Lima, PE',
      servidorUtc: '2026-12-28T21:24:34Z',
      enLinea: true,
    });
    http
      .expectOne((r) => r.url === `${SYSTEM_API_BASE_URL}/asistencia/marcaciones/recientes`)
      .flush({ items: [] });
  }

  it('submits immediately on Enter for 10-digit RFID and clears input after registration', () => {
    const fixture = TestBed.createComponent(TerminalAsistenciaPage);
    fixture.detectChanges();
    flushInitialLoads();
    fixture.detectChanges();

    const input: HTMLInputElement = fixture.nativeElement.querySelector('#terminal-codigo-input');
    input.value = '0001234567';
    input.dispatchEvent(new Event('input'));
    input.dispatchEvent(new KeyboardEvent('keydown', { key: 'Enter' }));

    const req = http.expectOne(`${SYSTEM_API_BASE_URL}/asistencia/marcar`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body.codigo).toBe('0001234567');
    expect(req.request.body.tipoMarcacion).toBe(1);
    expect(req.request.body.metodoIdentificacion).toBe(1);

    req.flush({
      id: 10,
      empleadoId: 1,
      numeroDocumento: '70894512',
      nombreCompleto: 'Valeria Torres',
      tipoMarcacion: 1,
      metodoIdentificacion: 1,
      fechaHoraUtc: '2026-12-28T21:25:00Z',
      fechaJornada: '2026-12-28',
      notas: null,
      esAlerta: false,
    });

    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toContain('70894512 - Valeria Torres');
    expect(input.value).toBe('');
  });

  it('auto-submits 8-digit DNI after debounce without blocking 10-digit input', () => {
    const fixture = TestBed.createComponent(TerminalAsistenciaPage);
    fixture.detectChanges();
    flushInitialLoads();

    const input: HTMLInputElement = fixture.nativeElement.querySelector('#terminal-codigo-input');
    input.value = '70894512';
    input.dispatchEvent(new Event('input'));

    vi.advanceTimersByTime(420);

    const req = http.expectOne(`${SYSTEM_API_BASE_URL}/asistencia/marcar`);
    expect(req.request.body.codigo).toBe('70894512');
    expect(req.request.body.metodoIdentificacion).toBe(2);
    req.flush({
      id: 11,
      empleadoId: 1,
      numeroDocumento: '70894512',
      nombreCompleto: 'Valeria Torres',
      tipoMarcacion: 1,
      metodoIdentificacion: 2,
      fechaHoraUtc: '2026-12-28T21:26:00Z',
      horaEntradaComputadaUtc: '2026-12-28T21:26:00Z',
      fechaJornada: '2026-12-28',
      notas: null,
      esAlerta: false,
    });

    fixture.detectChanges();
  });

  it('displays computed 07:30 entrada time and real punch time when marked before 07:30 Lima', () => {
    const fixture = TestBed.createComponent(TerminalAsistenciaPage);
    fixture.detectChanges();

    http.expectOne((r) => r.url === `${SYSTEM_API_BASE_URL}/asistencia/terminal/estado`).flush({
      terminalId: 1,
      codigo: 'TERM-001',
      nombre: 'Terminal Principal',
      ubicacion: 'Sede Principal · Lima, PE',
      servidorUtc: '2026-12-30T12:23:14Z',
      enLinea: true,
    });
    http
      .expectOne((r) => r.url === `${SYSTEM_API_BASE_URL}/asistencia/marcaciones/recientes`)
      .flush({
        items: [
          {
            id: 20,
            empleadoId: 1,
            numeroDocumento: '70894512',
            nombreCompleto: 'Valeria Torres',
            tipoMarcacion: 1,
            metodoIdentificacion: 2,
            fechaHoraUtc: '2026-12-30T12:23:14Z',
            horaEntradaComputadaUtc: '2026-12-30T12:30:00Z',
            fechaJornada: '2026-12-30',
            notas: null,
            esAlerta: false,
          },
        ],
      });

    fixture.detectChanges();
    const text = fixture.nativeElement.textContent;
    expect(text).toContain('07:30:00');
    expect(text).toContain('Marcado real:');
    expect(text).toContain('07:23:14');
  });
});
