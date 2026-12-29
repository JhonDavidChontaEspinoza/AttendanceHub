import { TestBed } from '@angular/core/testing';
import { describe, expect, it } from 'vitest';
import { SelectComponent } from './select.component';
import { SelectOption } from '../types';

const testOptions: SelectOption<number>[] = [
  { value: 1, label: 'Opción 1' },
  { value: 2, label: 'Opción 2' },
  { value: 3, label: 'Opción 3', disabled: true },
];

describe('SelectComponent', () => {
  function setup(value: number | null = null) {
    const fixture = TestBed.createComponent(SelectComponent);
    fixture.componentRef.setInput('options', testOptions);
    fixture.componentRef.setInput('placeholder', 'Seleccionar...');
    if (value !== null) {
      fixture.componentInstance.writeValue(value);
    }
    fixture.detectChanges();
    return fixture;
  }

  it('renders placeholder when no option is selected', () => {
    const fixture = setup();
    const trigger = fixture.nativeElement.querySelector('.select-trigger');
    expect(trigger?.textContent).toContain('Seleccionar...');
  });

  it('renders selected option label when value is set', () => {
    const fixture = setup(2);
    const trigger = fixture.nativeElement.querySelector('.select-trigger');
    expect(trigger?.textContent).toContain('Opción 2');
  });

  it('emits selectionChange when selectOption is called', () => {
    const fixture = setup();
    const emitted: any[] = [];
    fixture.componentInstance.selectionChange.subscribe((v) => emitted.push(v));

    (fixture.componentInstance as any).selectOption(testOptions[0]);
    expect(emitted).toEqual([1]);
  });

  it('clears selection when clearSelection is called', () => {
    const fixture = setup(1);
    const emitted: any[] = [];
    fixture.componentInstance.selectionChange.subscribe((v) => emitted.push(v));

    const event = new MouseEvent('click');
    (fixture.componentInstance as any).clearSelection(event);

    expect(emitted).toEqual([null]);
  });

  it('limits displayed options when maxItems is specified', () => {
    const fixture = setup();
    fixture.componentRef.setInput('maxItems', 2);
    fixture.detectChanges();

    const displayed = (fixture.componentInstance as any).displayedOptions();
    expect(displayed.length).toBe(2);
    expect(displayed[0].value).toBe(1);
    expect(displayed[1].value).toBe(2);
  });
});
