import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  HostListener,
  OnDestroy,
  OnInit,
  ViewChild,
  computed,
  inject,
  signal,
} from '@angular/core';
import { LucideDynamicIcon } from '@lucide/angular';
import { Subject, Subscription, debounceTime, filter, map } from 'rxjs';
import { AsistenciaFacade } from '../../data-access/asistencia.facade';
import {
  METODO_IDENTIFICACION,
  MarcacionReciente,
  MetodoIdentificacion,
  TIPO_MARCACION,
  TipoMarcacion,
} from '../../models/asistencia.model';

interface TipoMarcacionOption {
  value: TipoMarcacion;
  label: string;
  subtitle: string;
  icon: string;
  isAlert?: boolean;
}

const TIPO_OPTIONS: readonly TipoMarcacionOption[] = [
  {
    value: TIPO_MARCACION.ENTRADA,
    label: 'Entrada',
    subtitle: 'Inicio de jornada',
    icon: 'log-in',
  },
  {
    value: TIPO_MARCACION.SALIDA_ALMUERZO,
    label: 'Salida a Almuerzo',
    subtitle: 'Inicio de refrigerio',
    icon: 'utensils',
  },
  {
    value: TIPO_MARCACION.VOLVER_ALMUERZO,
    label: 'Volver de Almuerzo',
    subtitle: 'Fin de refrigerio',
    icon: 'coffee',
  },
  {
    value: TIPO_MARCACION.SALIDA,
    label: 'Salida',
    subtitle: 'Fin de jornada',
    icon: 'log-out',
  },
  {
    value: TIPO_MARCACION.EMERGENCIA,
    label: 'Emergencia',
    subtitle: 'Salida imprevista, médica o urgencia',
    icon: 'shield-alert',
    isAlert: true,
  },
];

const DNI_LENGTH = 8;
const RFID_LENGTH = 10;
const RFID_KEY_DELTA_MS = 50;

@Component({
  selector: 'app-terminal-asistencia-page',
  imports: [LucideDynamicIcon],
  providers: [AsistenciaFacade],
  templateUrl: './terminal-asistencia-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TerminalAsistenciaPage implements OnInit, OnDestroy {
  protected readonly facade = inject(AsistenciaFacade);

  @ViewChild('terminalRoot') private terminalRoot?: ElementRef<HTMLElement>;
  @ViewChild('codigoInput') private codigoInput?: ElementRef<HTMLInputElement>;

  protected readonly tipoOptions = TIPO_OPTIONS;
  protected readonly now = signal(new Date());
  protected readonly isFullscreen = signal(false);
  protected readonly codigo = signal('');
  protected readonly notas = signal('');

  protected readonly activeOption = computed(
    () => TIPO_OPTIONS.find((opt) => opt.value === this.facade.selectedTipo()) ?? TIPO_OPTIONS[0]
  );

  protected readonly formattedDate = computed(() => {
    const raw = new Intl.DateTimeFormat('es-PE', {
      weekday: 'long',
      day: '2-digit',
      month: 'long',
      year: 'numeric',
    }).format(this.now());

    return raw
      .split(' ')
      .map((part) => (part ? part.charAt(0).toUpperCase() + part.slice(1) : part))
      .join(' ');
  });

  protected readonly clockParts = computed(() => {
    const current = this.now();
    const hours24 = current.getHours();
    const period = hours24 >= 12 ? 'PM' : 'AM';
    const hours12 = hours24 % 12 || 12;
    return {
      hm: `${String(hours12).padStart(2, '0')}:${String(current.getMinutes()).padStart(2, '0')}`,
      seconds: String(current.getSeconds()).padStart(2, '0'),
      period,
    };
  });

  private readonly digitsInput$ = new Subject<string>();
  private clockTimer: ReturnType<typeof setInterval> | null = null;
  private inputSubscription: Subscription | null = null;
  private lastKeyTimestamp = 0;
  private rapidKeyCount = 0;

  ngOnInit(): void {
    this.facade.init();
    this.clockTimer = setInterval(() => this.now.set(new Date()), 1000);

    const eightDigitSub = this.digitsInput$
      .pipe(
        debounceTime(400),
        map((val) => val.trim()),
        filter((val) => /^\d{8}$/.test(val))
      )
      .subscribe((val) => {
        this.submitCodigo(val, METODO_IDENTIFICACION.DOCUMENTO);
      });

    const tenDigitSub = this.digitsInput$
      .pipe(
        debounceTime(60),
        map((val) => val.trim()),
        filter((val) => /^\d{10}$/.test(val))
      )
      .subscribe((val) => {
        const metodo =
          this.rapidKeyCount >= 5 ? METODO_IDENTIFICACION.RFID : METODO_IDENTIFICACION.DOCUMENTO;
        this.submitCodigo(val, metodo);
      });

    this.inputSubscription = new Subscription();
    this.inputSubscription.add(eightDigitSub);
    this.inputSubscription.add(tenDigitSub);

    queueMicrotask(() => this.focusCodigoInput());
  }

  ngOnDestroy(): void {
    if (this.clockTimer) {
      clearInterval(this.clockTimer);
    }
    this.inputSubscription?.unsubscribe();
  }

  @HostListener('document:fullscreenchange')
  protected onFullscreenChange(): void {
    this.isFullscreen.set(document.fullscreenElement !== null);
    queueMicrotask(() => this.focusCodigoInput());
  }

  @HostListener('window:online')
  protected onOnline(): void {
    this.facade.setOnline(true);
  }

  @HostListener('window:offline')
  protected onOffline(): void {
    this.facade.setOnline(false);
  }

  @HostListener('window:keydown', ['$event'])
  protected onWindowKeydown(event: KeyboardEvent): void {
    const active = document.activeElement as HTMLElement | null;
    if (
      active &&
      (active.tagName === 'TEXTAREA' ||
        (active.tagName === 'INPUT' && active !== this.codigoInput?.nativeElement))
    ) {
      return;
    }

    if (
      active !== this.codigoInput?.nativeElement &&
      !event.ctrlKey &&
      !event.altKey &&
      !event.metaKey &&
      event.key.length === 1
    ) {
      this.focusCodigoInput();
    }
  }

  protected async toggleFullscreen(): Promise<void> {
    if (document.fullscreenElement) {
      await document.exitFullscreen();
      return;
    }
    const target = this.terminalRoot?.nativeElement ?? document.documentElement;
    if (target.requestFullscreen) {
      await target.requestFullscreen();
    }
  }

  protected selectTipo(tipo: TipoMarcacion): void {
    this.facade.selectTipo(tipo);
    this.focusCodigoInput();
  }

  protected onCodigoKeydown(event: KeyboardEvent): void {
    const delta = event.timeStamp - this.lastKeyTimestamp;
    this.lastKeyTimestamp = event.timeStamp;

    if (event.key === 'Enter') {
      event.preventDefault();
      const val = this.codigo().trim();
      if (!val) {
        return;
      }
      const isRfidBurst =
        this.rapidKeyCount >= 5 || val.length === RFID_LENGTH;
      this.submitCodigo(
        val,
        isRfidBurst ? METODO_IDENTIFICACION.RFID : METODO_IDENTIFICACION.DOCUMENTO
      );
      return;
    }

    if (event.key.length === 1) {
      if (delta > 0 && delta < RFID_KEY_DELTA_MS) {
        this.rapidKeyCount++;
      } else {
        this.rapidKeyCount = 0;
      }
    }
  }

  protected onCodigoInput(event: Event): void {
    const value = (event.target as HTMLInputElement).value;
    this.codigo.set(value);
    const trimmed = value.trim();
    if (/^\d+$/.test(trimmed) && (trimmed.length === DNI_LENGTH || trimmed.length === RFID_LENGTH)) {
      this.digitsInput$.next(trimmed);
    } else {
      this.digitsInput$.next('');
    }
  }

  protected onNotasInput(event: Event): void {
    this.notas.set((event.target as HTMLInputElement).value);
  }

  protected confirmManual(): void {
    const val = this.codigo().trim();
    const metodo =
      val.length === RFID_LENGTH ? METODO_IDENTIFICACION.RFID : METODO_IDENTIFICACION.DOCUMENTO;
    this.submitCodigo(val, metodo);
  }

  protected formatHora(fechaUtc: string): string {
    const date = new Date(fechaUtc);
    return new Intl.DateTimeFormat('es-PE', {
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit',
      hour12: true,
    }).format(date);
  }

  protected tipoLabel(tipo: TipoMarcacion): string {
    return TIPO_OPTIONS.find((opt) => opt.value === tipo)?.label ?? 'Marcación';
  }

  protected badgeClass(item: MarcacionReciente): string {
    switch (item.tipoMarcacion) {
      case TIPO_MARCACION.ENTRADA:
        return 'bg-emerald-50 text-emerald-700 border-emerald-200';
      case TIPO_MARCACION.SALIDA_ALMUERZO:
        return 'bg-amber-50 text-amber-700 border-amber-200';
      case TIPO_MARCACION.VOLVER_ALMUERZO:
        return 'bg-blue-50 text-blue-700 border-blue-200';
      case TIPO_MARCACION.SALIDA:
        return 'bg-rose-50 text-rose-700 border-rose-200';
      case TIPO_MARCACION.EMERGENCIA:
        return 'bg-red-900 text-white border-red-900';
      default:
        return 'bg-neutral-100 text-neutral-700 border-neutral-200';
    }
  }

  protected dotClass(tipo: TipoMarcacion): string {
    switch (tipo) {
      case TIPO_MARCACION.ENTRADA:
        return 'bg-emerald-500';
      case TIPO_MARCACION.SALIDA_ALMUERZO:
        return 'bg-amber-500';
      case TIPO_MARCACION.VOLVER_ALMUERZO:
        return 'bg-blue-500';
      case TIPO_MARCACION.SALIDA:
        return 'bg-rose-500';
      case TIPO_MARCACION.EMERGENCIA:
        return 'bg-rose-300';
      default:
        return 'bg-neutral-400';
    }
  }

  protected activeChipClass(): string {
    switch (this.facade.selectedTipo()) {
      case TIPO_MARCACION.ENTRADA:
        return 'bg-emerald-50 text-emerald-700 border border-emerald-200';
      case TIPO_MARCACION.SALIDA_ALMUERZO:
        return 'bg-amber-50 text-amber-700 border border-amber-200';
      case TIPO_MARCACION.VOLVER_ALMUERZO:
        return 'bg-blue-50 text-blue-700 border border-blue-200';
      case TIPO_MARCACION.SALIDA:
        return 'bg-rose-50 text-rose-700 border border-rose-200';
      case TIPO_MARCACION.EMERGENCIA:
        return 'bg-red-900 text-white border border-red-900';
      default:
        return 'bg-neutral-100 text-neutral-700';
    }
  }

  protected cardButtonClass(option: TipoMarcacionOption): string {
    const selected = this.facade.selectedTipo() === option.value;
    if (option.isAlert) {
      return selected
        ? 'bg-gradient-to-r from-[#4c0519] via-[#5e0821] to-[#3b0414] text-white border-2 border-rose-400 shadow-md ring-2 ring-rose-500/30'
        : 'bg-gradient-to-r from-[#4c0519] via-[#5e0821] to-[#3b0414] text-white border border-dashed border-rose-300/60 opacity-95 hover:opacity-100';
    }

    switch (option.value) {
      case TIPO_MARCACION.ENTRADA:
        return selected
          ? 'bg-emerald-50/70 border-2 border-emerald-500 text-emerald-950 shadow-sm'
          : 'bg-emerald-50/30 border border-emerald-200/80 text-neutral-800 hover:bg-emerald-50/60';
      case TIPO_MARCACION.SALIDA_ALMUERZO:
        return selected
          ? 'bg-amber-50/80 border-2 border-amber-500 text-amber-950 shadow-sm'
          : 'bg-amber-50/35 border border-amber-200/80 text-neutral-800 hover:bg-amber-50/65';
      case TIPO_MARCACION.VOLVER_ALMUERZO:
        return selected
          ? 'bg-blue-50/80 border-2 border-blue-500 text-blue-950 shadow-sm'
          : 'bg-blue-50/35 border border-blue-200/80 text-neutral-800 hover:bg-blue-50/65';
      case TIPO_MARCACION.SALIDA:
        return selected
          ? 'bg-rose-50/80 border-2 border-rose-500 text-rose-950 shadow-sm'
          : 'bg-rose-50/35 border border-rose-200/80 text-neutral-800 hover:bg-rose-50/65';
      default:
        return 'bg-white border border-neutral-200';
    }
  }

  protected cardIconBoxClass(option: TipoMarcacionOption): string {
    if (option.isAlert) {
      return 'bg-rose-500 text-white';
    }
    switch (option.value) {
      case TIPO_MARCACION.ENTRADA:
        return 'bg-emerald-600 text-white';
      case TIPO_MARCACION.SALIDA_ALMUERZO:
        return 'bg-amber-500 text-white';
      case TIPO_MARCACION.VOLVER_ALMUERZO:
        return 'bg-blue-600 text-white';
      case TIPO_MARCACION.SALIDA:
        return 'bg-rose-600 text-white';
      default:
        return 'bg-neutral-600 text-white';
    }
  }

  protected cardSubtitleClass(option: TipoMarcacionOption): string {
    if (option.isAlert) {
      return 'text-rose-200';
    }
    switch (option.value) {
      case TIPO_MARCACION.ENTRADA:
        return 'text-emerald-700';
      case TIPO_MARCACION.SALIDA_ALMUERZO:
        return 'text-amber-700';
      case TIPO_MARCACION.VOLVER_ALMUERZO:
        return 'text-blue-700';
      case TIPO_MARCACION.SALIDA:
        return 'text-rose-700';
      default:
        return 'text-neutral-500';
    }
  }

  private submitCodigo(val: string, metodo: MetodoIdentificacion): void {
    if (!val || this.facade.submitting()) {
      return;
    }

    this.facade.marcar(val, metodo, this.notas(), (success) => {
      this.rapidKeyCount = 0;
      if (success) {
        this.codigo.set('');
        this.notas.set('');
        if (this.codigoInput?.nativeElement) {
          this.codigoInput.nativeElement.value = '';
        }
      }
      queueMicrotask(() => this.focusCodigoInput());
    });
  }

  private focusCodigoInput(): void {
    this.codigoInput?.nativeElement?.focus();
  }
}
