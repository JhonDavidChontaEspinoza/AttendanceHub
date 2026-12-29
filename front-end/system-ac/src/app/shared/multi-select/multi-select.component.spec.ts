import { TestBed } from '@angular/core/testing';
import { describe, expect, it } from 'vitest';
import { MultiSelectComponent } from './multi-select.component';
import { SelectOption } from '../types';

const testOptions: SelectOption<number>[] = [
  { value: 1, label: 'Desayuno' },
  { value: 2, label: 'Almuerzo' },
  { value: 3, label: 'Cena' },
];

describe('MultiSelectComponent', () => {
  function setup(initialValues: number[] = []) {
    const fixture = TestBed.createComponent(MultiSelectComponent);
    fixture.componentRef.setInput('options', testOptions);
    fixture.componentRef.setInput('placeholder', 'Seleccione comidas...');
    fixture.componentRef.setInput('maxChips', 2);
    fixture.componentInstance.writeValue(initialValues);
    fixture.detectChanges();
    return fixture;
  }

  it('renders placeholder when no options are selected', () => {
    const fixture = setup();
    expect(fixture.nativeElement.textContent).toContain('Seleccione comidas...');
  });

  it('renders chips for selected options', () => {
    const fixture = setup([1, 2]);
    const chips = fixture.nativeElement.querySelectorAll('.chip');
    expect(chips.length).toBe(2);
    expect(fixture.nativeElement.textContent).toContain('Desayuno');
    expect(fixture.nativeElement.textContent).toContain('Almuerzo');
  });

  it('toggles selection and emits array', () => {
    const fixture = setup([1]);
    const comp = fixture.componentInstance;
    const emitted: any[] = [];
    comp.selectionChange.subscribe((v) => emitted.push(v));

    (comp as any).toggleOption(testOptions[1]);
    expect(emitted).toEqual([[1, 2]]);

    (comp as any).toggleOption(testOptions[0]);
    expect(emitted).toEqual([[1, 2], [2]]);
  });

  it('supports selectAll and deselectAll', () => {
    const fixture = setup();
    const comp = fixture.componentInstance;
    const emitted: any[] = [];
    comp.selectionChange.subscribe((v) => emitted.push(v));

    (comp as any).selectAll();
    expect(emitted).toEqual([[1, 2, 3]]);

    (comp as any).deselectAll();
    expect(emitted).toEqual([[1, 2, 3], []]);
  });
});
