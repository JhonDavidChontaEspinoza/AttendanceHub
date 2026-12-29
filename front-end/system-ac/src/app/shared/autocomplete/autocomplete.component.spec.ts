import { TestBed } from '@angular/core/testing';
import { describe, expect, it } from 'vitest';
import { AutocompleteComponent } from './autocomplete.component';
import { SelectOption } from '../types';

const testOptions: SelectOption<string>[] = [
  { value: 'PE', label: 'Perú' },
  { value: 'CL', label: 'Chile' },
  { value: 'CO', label: 'Colombia' },
];

const manyOptions: SelectOption<number>[] = Array.from({ length: 25 }, (_, i) => ({
  value: i + 1,
  label: `Producto ${i + 1}`,
}));

describe('AutocompleteComponent', () => {
  function setup(options: SelectOption<any>[] = testOptions, maxItems = 10) {
    const fixture = TestBed.createComponent(AutocompleteComponent);
    fixture.componentRef.setInput('options', options);
    fixture.componentRef.setInput('placeholder', 'Buscar país...');
    fixture.componentRef.setInput('maxItems', maxItems);
    fixture.detectChanges();
    return fixture;
  }

  it('renders input with placeholder', () => {
    const fixture = setup();
    const inputEl = fixture.nativeElement.querySelector('input') as HTMLInputElement;
    expect(inputEl.placeholder).toBe('Buscar país...');
  });

  it('filters options based on query text', () => {
    const fixture = setup();
    const comp = fixture.componentInstance;

    (comp as any).queryText.set('col');
    fixture.detectChanges();

    const filtered = (comp as any).filteredOptions();
    expect(filtered.length).toBe(1);
    expect(filtered[0].label).toBe('Colombia');
  });

  it('filters accent-insensitively (e.g. peru matches Perú)', () => {
    const fixture = setup();
    const comp = fixture.componentInstance;

    (comp as any).queryText.set('peru');
    fixture.detectChanges();

    const filtered = (comp as any).filteredOptions();
    expect(filtered.length).toBe(1);
    expect(filtered[0].label).toBe('Perú');
  });

  it('limits displayed options to maxItems (default 10 items maximum)', () => {
    const fixture = setup(manyOptions, 10);
    const comp = fixture.componentInstance;

    const filtered = (comp as any).filteredOptions();
    expect(filtered.length).toBe(10);
    expect(filtered[0].label).toBe('Producto 1');
    expect(filtered[9].label).toBe('Producto 10');
  });

  it('respects a custom maxItems limit', () => {
    const fixture = setup(manyOptions, 5);
    const comp = fixture.componentInstance;

    const filtered = (comp as any).filteredOptions();
    expect(filtered.length).toBe(5);
  });

  it('emits selection and updates text on selectOption', () => {
    const fixture = setup();
    const comp = fixture.componentInstance;
    const emitted: any[] = [];
    comp.selectionChange.subscribe((v) => emitted.push(v));

    (comp as any).selectOption(testOptions[0]);
    expect(emitted).toEqual(['PE']);
    expect((comp as any).queryText()).toBe('Perú');
  });

  it('clears selection when clearQuery is called', () => {
    const fixture = setup();
    const comp = fixture.componentInstance;
    const emitted: any[] = [];
    comp.selectionChange.subscribe((v) => emitted.push(v));

    (comp as any).selectOption(testOptions[0]);
    (comp as any).clearQuery(new MouseEvent('click'));

    expect(emitted).toEqual(['PE', null]);
    expect((comp as any).queryText()).toBe('');
  });

  it('preserves typed queryText when options update while no value is selected', () => {
    const fixture = setup();
    const comp = fixture.componentInstance;

    (comp as any).queryText.set('agua');
    fixture.detectChanges();

    fixture.componentRef.setInput('options', [
      ...testOptions,
      { value: 3234, label: '001020100001 - Agua San Mateo' },
    ]);
    fixture.detectChanges();

    expect((comp as any).queryText()).toBe('agua');
    expect((comp as any).filteredOptions()).toEqual([
      { value: 3234, label: '001020100001 - Agua San Mateo' },
    ]);
  });

  it('shows searching message in dropdown when loading is true and no options match', () => {
    const fixture = setup([]);
    fixture.componentRef.setInput('loading', true);
    const comp = fixture.componentInstance;

    (comp as any).open();
    fixture.detectChanges();

    const emptyItem = document.querySelector('.empty-state');
    expect(emptyItem?.textContent?.trim()).toBe('Buscando…');
  });
});
