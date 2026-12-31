import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { SYSTEM_API_BASE_URL } from '../../../../core/api.config';
import { EmpleadoFormModal } from './empleado-form-modal';

describe('EmpleadoFormModal', () => {
  let http: HttpTestingController;

  beforeEach(async () => {
    vi.useFakeTimers();

    await TestBed.configureTestingModule({
      imports: [EmpleadoFormModal],
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }).compileComponents();

    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    vi.useRealTimers();
    http.verify();
  });

  it('auto-queries RENIEC after debounce for 8-digit DNI, locks Nombres/Apellidos while loading, and populates + unlocks on response', () => {
    const fixture = TestBed.createComponent(EmpleadoFormModal);
    fixture.detectChanges();

    const docInput: HTMLInputElement = fixture.nativeElement.querySelector('#emp-num-doc');
    const nombresInput: HTMLInputElement = fixture.nativeElement.querySelector('#emp-nombres');
    const apellidosInput: HTMLInputElement = fixture.nativeElement.querySelector('#emp-apellidos');

    docInput.value = '70894512';
    docInput.dispatchEvent(new Event('input'));

    // Antes de completar la pausa (650ms) no debe consultar la API
    vi.advanceTimersByTime(400);
    http.expectNone(`${SYSTEM_API_BASE_URL}/consultas/dni/70894512`);

    vi.advanceTimersByTime(260);
    fixture.detectChanges();

    const req = http.expectOne(`${SYSTEM_API_BASE_URL}/consultas/dni/70894512`);
    expect(req.request.method).toBe('GET');

    // Bloqueados mientras consulta RENIEC
    expect(nombresInput.disabled).toBe(true);
    expect(apellidosInput.disabled).toBe(true);
    expect(fixture.nativeElement.textContent).toContain('Consultando RENIEC...');

    req.flush({
      dni: '70894512',
      nombres: 'JUAN DAVID',
      apellidoPaterno: 'CHONTA',
      apellidoMaterno: 'ESPINOZA',
      nombreCompleto: 'JUAN DAVID CHONTA ESPINOZA',
      codVerifica: '1',
    });

    fixture.detectChanges();

    expect(nombresInput.disabled).toBe(false);
    expect(apellidosInput.disabled).toBe(false);
    expect(nombresInput.value).toBe('JUAN DAVID');
    expect(apellidosInput.value).toBe('CHONTA ESPINOZA');
    expect(fixture.nativeElement.textContent).toContain('Encontrado');
  });

  it('debounces rapid edits/replacements, clears previous RENIEC data, and uses in-memory cache for repeated DNIs', () => {
    const fixture = TestBed.createComponent(EmpleadoFormModal);
    fixture.detectChanges();

    const docInput: HTMLInputElement = fixture.nativeElement.querySelector('#emp-num-doc');
    const nombresInput: HTMLInputElement = fixture.nativeElement.querySelector('#emp-nombres');
    const apellidosInput: HTMLInputElement = fixture.nativeElement.querySelector('#emp-apellidos');

    // Primer DNI
    docInput.value = '10012129';
    docInput.dispatchEvent(new Event('input'));
    vi.advanceTimersByTime(660);

    const req1 = http.expectOne(`${SYSTEM_API_BASE_URL}/consultas/dni/10012129`);
    req1.flush({
      dni: '10012129',
      nombres: 'DAVID',
      apellidoPaterno: 'LOVON',
      apellidoMaterno: 'TINTAYA',
      nombreCompleto: 'DAVID LOVON TINTAYA',
      codVerifica: '1',
    });
    fixture.detectChanges();
    expect(nombresInput.value).toBe('DAVID');

    // Usuario borra y pega otro DNI rápidamente antes del debounce -> limpia los datos previos y solo consulta el último
    docInput.value = '1001212';
    docInput.dispatchEvent(new Event('input'));
    fixture.detectChanges();
    expect(nombresInput.value).toBe('');
    expect(apellidosInput.value).toBe('');

    vi.advanceTimersByTime(200);
    docInput.value = '10012120';
    docInput.dispatchEvent(new Event('input'));
    vi.advanceTimersByTime(660);

    const req2 = http.expectOne(`${SYSTEM_API_BASE_URL}/consultas/dni/10012120`);
    req2.flush({
      dni: '10012120',
      nombres: 'CIRO',
      apellidoPaterno: 'CHILCA',
      apellidoMaterno: 'TARCO',
      nombreCompleto: 'CIRO CHILCA TARCO',
      codVerifica: '2',
    });
    fixture.detectChanges();
    expect(nombresInput.value).toBe('CIRO');

    // Si vuelve a pegar el primer DNI, usa caché sin volver a llamar a la API
    docInput.value = '10012129';
    docInput.dispatchEvent(new Event('input'));
    vi.advanceTimersByTime(660);
    fixture.detectChanges();

    http.expectNone(`${SYSTEM_API_BASE_URL}/consultas/dni/10012129`);
    expect(nombresInput.value).toBe('DAVID');
    expect(apellidosInput.value).toBe('LOVON TINTAYA');
  });

  it('unlocks Nombres and Apellidos if RENIEC lookup fails', () => {
    const fixture = TestBed.createComponent(EmpleadoFormModal);
    fixture.detectChanges();

    const docInput: HTMLInputElement = fixture.nativeElement.querySelector('#emp-num-doc');
    const nombresInput: HTMLInputElement = fixture.nativeElement.querySelector('#emp-nombres');
    const apellidosInput: HTMLInputElement = fixture.nativeElement.querySelector('#emp-apellidos');

    docInput.value = '00000000';
    docInput.dispatchEvent(new Event('input'));

    vi.advanceTimersByTime(660);
    fixture.detectChanges();

    const req = http.expectOne(`${SYSTEM_API_BASE_URL}/consultas/dni/00000000`);
    expect(nombresInput.disabled).toBe(true);
    expect(apellidosInput.disabled).toBe(true);

    req.flush('No se encontraron datos para el DNI consultado.', { status: 400, statusText: 'Bad Request' });
    fixture.detectChanges();

    expect(nombresInput.disabled).toBe(false);
    expect(apellidosInput.disabled).toBe(false);
    expect(fixture.nativeElement.textContent).toContain('No se encontraron datos para el DNI consultado.');
  });

  it('does not query RENIEC when document type is not DNI', () => {
    const fixture = TestBed.createComponent(EmpleadoFormModal);
    fixture.detectChanges();

    const trigger: HTMLButtonElement = fixture.nativeElement.querySelector('app-select button.select-trigger');
    trigger.click();
    fixture.detectChanges();

    const options = Array.from(document.body.querySelectorAll('[role="option"]')) as HTMLElement[];
    const ceOption = options.find((el) => el.textContent?.includes('Carnet de Extranjería'));
    expect(ceOption).toBeTruthy();
    ceOption!.click();
    fixture.detectChanges();

    expect(trigger.textContent).toContain('Carnet de Extranjería');

    const docInput: HTMLInputElement = fixture.nativeElement.querySelector('#emp-num-doc');
    docInput.value = '12345678';
    docInput.dispatchEvent(new Event('input'));

    vi.advanceTimersByTime(700);
    fixture.detectChanges();

    http.expectNone(`${SYSTEM_API_BASE_URL}/consultas/dni/12345678`);
  });

  it('does not auto-query RENIEC in edit mode', () => {
    const fixture = TestBed.createComponent(EmpleadoFormModal);
    fixture.componentRef.setInput('empleado', {
      id: 5,
      tipoDocumento: 1,
      numeroDocumento: '70894512',
      codigoRfid: null,
      nombres: 'JUAN DAVID',
      apellidos: 'CHONTA ESPINOZA',
      nombreCompleto: 'JUAN DAVID CHONTA ESPINOZA',
      cargo: null,
      operacionId: null,
      activo: true,
    });
    fixture.detectChanges();

    vi.advanceTimersByTime(700);
    http.expectNone(`${SYSTEM_API_BASE_URL}/consultas/dni/70894512`);
  });
});
