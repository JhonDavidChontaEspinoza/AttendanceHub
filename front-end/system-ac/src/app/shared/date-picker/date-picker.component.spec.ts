import { TestBed } from '@angular/core/testing';
import { describe, expect, it } from 'vitest';
import { DatePickerComponent } from './date-picker.component';

describe('DatePickerComponent', () => {
  function setup(value: string | null = null) {
    const fixture = TestBed.createComponent(DatePickerComponent);
    if (value) {
      fixture.componentInstance.writeValue(value);
    }
    fixture.detectChanges();
    return fixture;
  }

  it('renders input with DD/MM/YYYY placeholder and formatted display value', () => {
    const fixture = setup('2026-11-06');
    const inputEl = fixture.nativeElement.querySelector('input') as HTMLInputElement;
    expect(inputEl.placeholder).toBe('DD/MM/YYYY');
    expect(inputEl.value).toBe('06/11/2026');
  });

  it('formats [value] input as DD/MM/YYYY while keeping ISO value internally', () => {
    const fixture = TestBed.createComponent(DatePickerComponent);
    fixture.componentRef.setInput('value', '2026-11-01');
    fixture.detectChanges();
    const inputEl = fixture.nativeElement.querySelector('input') as HTMLInputElement;
    expect(inputEl.value).toBe('01/11/2026');
  });

  it('navigates months', () => {
    const fixture = setup('2026-11-06');
    const comp = fixture.componentInstance;

    expect((comp as any).currentMonthLabel()).toBe('Noviembre 2026');

    (comp as any).nextMonth();
    fixture.detectChanges();
    expect((comp as any).currentMonthLabel()).toBe('Diciembre 2026');

    (comp as any).prevMonth();
    fixture.detectChanges();
    expect((comp as any).currentMonthLabel()).toBe('Noviembre 2026');
  });

  it('emits ISO date on selectDay and displays DD/MM/YYYY', () => {
    const fixture = setup('2026-11-01');
    const comp = fixture.componentInstance;
    const emitted: any[] = [];
    comp.dateChange.subscribe((v) => emitted.push(v));

    const day = (comp as any).calendarDays().find((d: any) => d.isCurrentMonth && d.dayNumber === 15);
    expect(day).toBeDefined();

    (comp as any).selectDay(day);
    fixture.detectChanges();
    expect(emitted).toEqual(['2026-11-15']);
    const inputEl = fixture.nativeElement.querySelector('input') as HTMLInputElement;
    expect(inputEl.value).toBe('15/11/2026');
  });

  it('parses manual DD/MM/YYYY input and emits ISO YYYY-MM-DD', () => {
    const fixture = setup();
    const comp = fixture.componentInstance;
    const emitted: (string | null)[] = [];
    comp.dateChange.subscribe((v) => emitted.push(v));

    const inputEl = fixture.nativeElement.querySelector('input') as HTMLInputElement;
    inputEl.value = '25/12/2026';
    inputEl.dispatchEvent(new Event('input'));
    fixture.detectChanges();

    expect(emitted).toEqual(['2026-12-25']);
    expect(inputEl.value).toBe('25/12/2026');
  });

  it('ignores invalid manual dates and restores last valid date on blur', () => {
    const fixture = setup('2026-11-06');
    const comp = fixture.componentInstance;
    const emitted: (string | null)[] = [];
    comp.dateChange.subscribe((v) => emitted.push(v));

    const inputEl = fixture.nativeElement.querySelector('input') as HTMLInputElement;
    inputEl.value = '31/02/2026';
    inputEl.dispatchEvent(new Event('input'));
    fixture.detectChanges();
    expect(emitted).toEqual([]);

    inputEl.dispatchEvent(new Event('blur'));
    fixture.detectChanges();
    expect(inputEl.value).toBe('06/11/2026');
  });

  it('clears date on clearDate', () => {
    const fixture = setup('2026-11-06');
    const comp = fixture.componentInstance;
    const emitted: any[] = [];
    comp.dateChange.subscribe((v) => emitted.push(v));

    (comp as any).clearDate();
    fixture.detectChanges();
    expect(emitted).toEqual([null]);
    expect((comp as any).selectedDate()).toBeNull();
    const inputEl = fixture.nativeElement.querySelector('input') as HTMLInputElement;
    expect(inputEl.value).toBe('');
  });
});
