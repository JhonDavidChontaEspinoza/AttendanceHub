import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  OnInit,
  inject,
  input,
  output,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import {
  EMPTY,
  catchError,
  combineLatest,
  debounceTime,
  distinctUntilChanged,
  finalize,
  map,
  of,
  startWith,
  switchMap,
  tap,
} from 'rxjs';
import {
  DniConsultaResult,
  SystemApiService,
  apiErrorMessage,
} from '../../../../core/system-api.service';
import { SelectComponent, SelectOption } from '../../../../shared';
import {
  Empleado,
  SaveEmpleadoPayload,
  TipoDocumentoIdentidad,
} from '../../models/empleado.model';

type DniLookupStatus = 'idle' | 'loading' | 'found' | 'error';

const DNI_DEBOUNCE_MS = 650;

@Component({
  selector: 'app-empleado-form-modal',
  imports: [ReactiveFormsModule, SelectComponent],
  templateUrl: './empleado-form-modal.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EmpleadoFormModal implements OnInit {
  private readonly systemApi = inject(SystemApiService);
  private readonly destroyRef = inject(DestroyRef);

  readonly empleado = input<Empleado | null>(null);
  readonly busy = input<boolean>(false);
  readonly serverError = input<string | null>(null);

  readonly saveSubmitted = output<SaveEmpleadoPayload>();
  readonly cancelled = output<void>();

  protected readonly localError = signal<string | null>(null);
  protected readonly isDni = signal<boolean>(true);
  protected readonly dniLookupStatus = signal<DniLookupStatus>('idle');
  protected readonly dniLookupMessage = signal<string | null>(null);

  protected readonly tipoDocumentoOptions: readonly SelectOption<TipoDocumentoIdentidad>[] = [
    { value: 1, label: 'DNI (8 dígitos)' },
    { value: 2, label: 'Carnet de Extranjería' },
    { value: 3, label: 'Otro' },
  ];

  private readonly dniCache = new Map<string, DniConsultaResult>();
  private lastLookedUpDni: string | null = null;
  private filledFromReniec = false;

  protected readonly form = new FormGroup({
    tipoDocumento: new FormControl<TipoDocumentoIdentidad>(1, { nonNullable: true }),
    numeroDocumento: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(20)],
    }),
    codigoRfid: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(64)],
    }),
    nombres: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(120)],
    }),
    apellidos: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(120)],
    }),
    cargo: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(100)],
    }),
  });

  ngOnInit(): void {
    const current = this.empleado();
    if (current) {
      this.form.patchValue({
        tipoDocumento: current.tipoDocumento,
        numeroDocumento: current.numeroDocumento,
        codigoRfid: current.codigoRfid ?? '',
        nombres: current.nombres,
        apellidos: current.apellidos,
        cargo: current.cargo ?? '',
      });
      this.isDni.set(Number(current.tipoDocumento) === 1);
      return;
    }

    this.setupDniAutoLookup();
  }

  protected onRfidEnter(event: Event): void {
    // Evita enviar el modal al escanear la tarjeta RFID con Enter para enrolarla.
    event.preventDefault();
  }

  protected submit(): void {
    this.localError.set(null);
    if (this.dniLookupStatus() === 'loading') {
      return;
    }

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      this.localError.set('Completa los campos obligatorios.');
      return;
    }

    const raw = this.form.getRawValue();
    this.saveSubmitted.emit({
      tipoDocumento: Number(raw.tipoDocumento) as TipoDocumentoIdentidad,
      numeroDocumento: raw.numeroDocumento.trim(),
      codigoRfid: raw.codigoRfid.trim() || null,
      nombres: raw.nombres.trim(),
      apellidos: raw.apellidos.trim(),
      cargo: raw.cargo.trim() || null,
      operacionId: this.empleado()?.operacionId ?? null,
    });
  }

  private setupDniAutoLookup(): void {
    const tipo$ = this.form.controls.tipoDocumento.valueChanges.pipe(
      startWith(this.form.controls.tipoDocumento.value),
      map((tipo) => Number(tipo) === 1)
    );

    const numero$ = this.form.controls.numeroDocumento.valueChanges.pipe(
      startWith(this.form.controls.numeroDocumento.value),
      map((val) => val.trim())
    );

    combineLatest([tipo$, numero$])
      .pipe(
        distinctUntilChanged(([prevDni, prevNum], [currDni, currNum]) =>
          prevDni === currDni && prevNum === currNum
        ),
        tap(([isDni, numero]) => {
          this.isDni.set(isDni);

          if (!isDni || numero !== this.lastLookedUpDni) {
            this.lastLookedUpDni = null;
            this.resetLookupState(!isDni || this.filledFromReniec);
          }
        }),
        debounceTime(DNI_DEBOUNCE_MS),
        switchMap(([isDni, numero]) => {
          if (!isDni || !/^\d{8}$/.test(numero)) {
            return EMPTY;
          }

          if (numero === this.lastLookedUpDni) {
            return EMPTY;
          }

          this.lastLookedUpDni = numero;

          const cached = this.dniCache.get(numero);
          if (cached) {
            return of(cached);
          }

          this.dniLookupStatus.set('loading');
          this.dniLookupMessage.set('Consultando RENIEC...');
          this.setPersonalFieldsLocked(true);

          return this.systemApi.consultarDni(numero).pipe(
            tap((res) => this.dniCache.set(numero, res)),
            finalize(() => this.setPersonalFieldsLocked(false)),
            catchError((err: unknown) => {
              this.filledFromReniec = false;
              this.dniLookupStatus.set('error');
              this.dniLookupMessage.set(apiErrorMessage(err));
              return EMPTY;
            })
          );
        }),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe((res) => {
        const apellidos = [res.apellidoPaterno, res.apellidoMaterno].filter(Boolean).join(' ').trim();
        this.form.patchValue(
          {
            nombres: res.nombres,
            apellidos,
          },
          { emitEvent: false }
        );
        this.filledFromReniec = true;
        this.dniLookupStatus.set('found');
        this.dniLookupMessage.set('Datos obtenidos de RENIEC');
      });
  }

  private setPersonalFieldsLocked(locked: boolean): void {
    if (locked) {
      this.form.controls.nombres.disable({ emitEvent: false });
      this.form.controls.apellidos.disable({ emitEvent: false });
    } else {
      this.form.controls.nombres.enable({ emitEvent: false });
      this.form.controls.apellidos.enable({ emitEvent: false });
    }
  }

  private resetLookupState(clearAutoFilledNames: boolean): void {
    this.setPersonalFieldsLocked(false);
    if (clearAutoFilledNames && this.filledFromReniec) {
      this.form.patchValue({ nombres: '', apellidos: '' }, { emitEvent: false });
      this.filledFromReniec = false;
    }
    this.dniLookupStatus.set('idle');
    this.dniLookupMessage.set(null);
  }
}
