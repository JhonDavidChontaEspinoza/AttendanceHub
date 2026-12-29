import { OverlayModule } from '@angular/cdk/overlay';
import { CommonModule } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  computed,
  forwardRef,
  input,
  linkedSignal,
  output,
  signal,
  viewChild,
} from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { SelectOption, DROPDOWN_POSITIONS } from '../types';

@Component({
  selector: 'app-multi-select',
  standalone: true,
  imports: [CommonModule, OverlayModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => MultiSelectComponent),
      multi: true,
    },
  ],
  styles: [`
    :host { display: block; width: 100%; }
    .multi-select-wrap { position: relative; width: 100%; }
    .trigger-box {
      display: flex; align-items: center; justify-content: space-between;
      width: 100%; min-height: var(--control-height, 2.5rem); padding: 0.25rem 0.75rem;
      background: var(--color-surface, #ffffff); border: 1px solid var(--color-neutral-300, #c3c9cf);
      border-radius: var(--radius-sm, 0.25rem); cursor: pointer; user-select: none;
      transition: border-color 0.15s, box-shadow 0.15s;
    }
    .trigger-box:hover:not(.disabled) { border-color: var(--color-neutral-400, #9aa3ac); }
    .trigger-box:focus-visible, .trigger-box.expanded {
      border-color: var(--color-primary-600, #1673d0);
      box-shadow: var(--shadow-focus, 0 0 0 3px rgba(22, 115, 208, 0.35)); outline: none;
    }
    .trigger-box.disabled { opacity: 0.55; cursor: not-allowed; background: var(--color-surface-muted, #f7f8f9); }
    .placeholder-text { color: var(--color-neutral-400, #9aa3ac); font-size: var(--text-sm, 0.875rem); }
    .chips-container { display: flex; flex-wrap: wrap; gap: 0.25rem; align-items: center; }
    .chip {
      display: inline-flex; align-items: center; gap: 0.25rem; padding: 0.125rem 0.5rem;
      background: var(--color-primary-50, #eff6ff); color: var(--color-primary-800, #124c8a);
      border: 1px solid var(--color-primary-100, #dbeafe); border-radius: 9999px;
      font-size: var(--text-xs, 0.75rem); font-weight: 500; max-width: 12rem;
    }
    .chip-remove { cursor: pointer; opacity: 0.7; font-weight: 700; }
    .chip-remove:hover { opacity: 1; }
    .chip-extra {
      display: inline-flex; align-items: center; padding: 0.125rem 0.375rem;
      background: var(--color-neutral-100, #eef0f2); color: var(--color-neutral-700, #3f4851);
      border-radius: 9999px; font-size: var(--text-xs, 0.75rem);
    }
    .dropdown-panel {
      width: 100%; background: var(--color-surface, #ffffff);
      border: 1px solid var(--color-border, #dde1e5); border-radius: var(--radius-md, 0.375rem);
      box-shadow: var(--shadow-popover, 0 8px 24px rgba(20, 24, 28, 0.14));
      max-height: 20rem; overflow: hidden; display: flex; flex-direction: column; z-index: 1000;
      box-sizing: border-box;
    }
    .search-box {
      padding: 0.5rem; border-bottom: 1px solid var(--color-border, #dde1e5);
      background: var(--color-surface-muted, #f7f8f9);
    }
    .search-input {
      width: 100%; height: 2rem; padding-inline: 0.5rem; background: var(--color-surface, #ffffff);
      border: 1px solid var(--color-neutral-300, #c3c9cf); border-radius: var(--radius-sm, 0.25rem);
      font-size: var(--text-xs, 0.75rem); color: var(--color-text, #232930); outline: none;
    }
    .search-input:focus { border-color: var(--color-primary-600, #1673d0); }
    .actions-bar {
      display: flex; align-items: center; justify-content: space-between; padding: 0.375rem 0.75rem;
      font-size: var(--text-xs, 0.75rem); border-bottom: 1px solid var(--color-border, #dde1e5);
      color: var(--color-text-muted, #6f7a85);
    }
    .action-link {
      color: var(--color-primary-600, #1673d0); font-weight: 500; cursor: pointer;
      background: none; border: none; padding: 0;
    }
    .action-link:hover { text-decoration: underline; }
    .options-scroll { max-height: 12rem; overflow-y: auto; list-style: none; margin: 0; padding: 0.25rem 0; }
    .option-row {
      display: flex; align-items: center; gap: 0.5rem; padding: 0.375rem 0.75rem;
      font-size: var(--text-sm, 0.875rem); cursor: pointer; transition: background-color 0.1s;
    }
    .option-row:hover:not(.disabled) { background: var(--color-primary-50, #eff6ff); }
    .option-row.selected { background: var(--color-primary-100, #dbeafe); font-weight: 500; }
    .option-row.disabled { opacity: 0.45; cursor: not-allowed; }
    .option-desc { font-size: var(--text-xs, 0.75rem); color: var(--color-text-muted, #6f7a85); }
    .panel-footer {
      display: flex; align-items: center; justify-content: space-between; padding: 0.5rem 0.75rem;
      border-top: 1px solid var(--color-border, #dde1e5); font-size: var(--text-xs, 0.75rem);
      background: var(--color-surface-muted, #f7f8f9); color: var(--color-text-muted, #6f7a85);
    }
    .icon-btn {
      display: inline-flex; align-items: center; justify-content: center; padding: 0.125rem;
      color: var(--color-neutral-400, #9aa3ac); cursor: pointer;
    }
    .icon-btn:hover { color: var(--color-neutral-700, #3f4851); }
    .chevron { transition: transform 0.2s ease; color: var(--color-neutral-500, #6f7a85); }
    .chevron.rotated { transform: rotate(180deg); }
  `],
  template: `
    <div class="multi-select-wrap">
      <div
        #triggerEl
        #trigger="cdkOverlayOrigin"
        cdkOverlayOrigin
        tabindex="0"
        role="combobox"
        [id]="id()"
        [class.disabled]="disabledState()"
        [class.expanded]="isOpen()"
        class="trigger-box"
        aria-haspopup="listbox"
        [attr.aria-expanded]="isOpen()"
        (click)="toggleOpen()"
        (keydown)="onKeydown($event)"
      >
        <div class="chips-container flex-1 min-w-0">
          @if (selectedOptions().length === 0) {
            <span class="placeholder-text truncate">{{ placeholder() }}</span>
          } @else {
            @for (opt of displayedChips(); track opt.value) {
              <span class="chip">
                <span class="truncate">{{ opt.label }}</span>
                @if (!disabledState()) {
                  <span
                    role="button"
                    class="chip-remove"
                    title="Remover"
                    (click)="removeOption(opt.value, $event)"
                  >
                    ×
                  </span>
                }
              </span>
            }

            @if (remainingCount() > 0) {
              <span class="chip-extra">+{{ remainingCount() }} más</span>
            }
          }
        </div>

        <div class="flex items-center gap-1 shrink-0 ml-2">
          @if (selectedValues().length > 0 && !disabledState()) {
            <span
              role="button"
              tabindex="0"
              class="icon-btn"
              title="Limpiar todo"
              (click)="clearAll($event)"
            >
              <svg xmlns="http://www.w3.org/2000/svg" class="size-4" viewBox="0 0 20 20" fill="currentColor">
                <path fill-rule="evenodd" d="M4.293 4.293a1 1 0 011.414 0L10 8.586l4.293-4.293a1 1 0 111.414 1.414L11.414 10l4.293 4.293a1 1 0 01-1.414 1.414L10 11.414l-4.293 4.293a1 1 0 01-1.414-1.414L8.586 10 4.293 5.707a1 1 0 010-1.414z" clip-rule="evenodd" />
              </svg>
            </span>
          }

          <svg
            xmlns="http://www.w3.org/2000/svg"
            class="chevron size-4"
            [class.rotated]="isOpen()"
            viewBox="0 0 20 20"
            fill="currentColor"
          >
            <path fill-rule="evenodd" d="M5.293 7.293a1 1 0 011.414 0L10 10.586l3.293-3.293a1 1 0 111.414 1.414l-4 4a1 1 0 01-1.414 0l-4-4a1 1 0 010-1.414z" clip-rule="evenodd" />
          </svg>
        </div>
      </div>

      <ng-template
        cdkConnectedOverlay
        [cdkConnectedOverlayOrigin]="trigger"
        [cdkConnectedOverlayOpen]="isOpen()"
        [cdkConnectedOverlayHasBackdrop]="true"
        cdkConnectedOverlayBackdropClass="cdk-overlay-transparent-backdrop"
        [cdkConnectedOverlayPositions]="positions"
        [cdkConnectedOverlayWidth]="overlayWidth() ?? 'auto'"
        (backdropClick)="close()"
        (detach)="close()"
      >
        <div class="dropdown-panel" role="listbox" tabindex="-1">
          @if (showSearch()) {
            <div class="search-box">
              <input
                type="text"
                class="search-input"
                [placeholder]="searchPlaceholder()"
                [value]="searchText()"
                (input)="onSearchInput($event)"
                (click)="$event.stopPropagation()"
              />
            </div>
          }

          @if (showSelectAll()) {
            <div class="actions-bar">
              <span>{{ selectedValues().length }} seleccionados</span>
              <div class="flex gap-2">
                <button type="button" class="action-link" (click)="selectAll()">Todos</button>
                <span>|</span>
                <button type="button" class="action-link" (click)="deselectAll()">Ninguno</button>
              </div>
            </div>
          }

          <ul class="options-scroll">
            @for (opt of filteredOptions(); track opt.value) {
              <li
                role="option"
                [attr.aria-selected]="isSelected(opt.value)"
                [attr.aria-disabled]="opt.disabled"
                [class.selected]="isSelected(opt.value)"
                [class.disabled]="opt.disabled"
                class="option-row"
                (click)="toggleOption(opt)"
              >
                <input
                  type="checkbox"
                  class="size-4 rounded accent-primary-600"
                  [checked]="isSelected(opt.value)"
                  [disabled]="opt.disabled"
                  (click)="$event.stopPropagation()"
                  (change)="toggleOption(opt)"
                />
                <div class="flex flex-col min-w-0">
                  <span class="truncate">{{ opt.label }}</span>
                  @if (opt.description) {
                    <span class="option-desc truncate">{{ opt.description }}</span>
                  }
                </div>
              </li>
            } @empty {
              <li class="p-3 text-center text-xs text-neutral-500">No se encontraron opciones</li>
            }
          </ul>

          <div class="panel-footer">
            <span>Total: {{ filteredOptions().length }}</span>
            <button type="button" class="action-link" (click)="close()">Listo</button>
          </div>
        </div>
      </ng-template>
    </div>
  `,
})
export class MultiSelectComponent implements ControlValueAccessor {
  readonly triggerEl = viewChild<ElementRef<HTMLElement>>('triggerEl');

  readonly options = input<readonly SelectOption[]>([]);
  readonly placeholder = input<string>('Seleccione opciones...');
  readonly disabled = input<boolean>(false);
  readonly showSearch = input<boolean>(true);
  readonly searchPlaceholder = input<string>('Filtrar...');
  readonly showSelectAll = input<boolean>(true);
  readonly maxChips = input<number>(2);
  readonly id = input<string>('');
  readonly value = input<any[] | undefined>(undefined);

  readonly selectionChange = output<any[]>();

  protected readonly positions = DROPDOWN_POSITIONS;
  protected readonly overlayWidth = signal<number | null>(null);
  protected readonly selectedValues = linkedSignal<any[]>(() =>
    this.value() !== undefined && Array.isArray(this.value()) ? [...(this.value() ?? [])] : []
  );
  protected readonly isOpen = signal<boolean>(false);
  protected readonly isFormDisabled = signal<boolean>(false);
  protected readonly searchText = signal<string>('');

  protected readonly disabledState = computed(() => this.disabled() || this.isFormDisabled());

  protected readonly selectedOptions = computed(() => {
    const vals = new Set(this.selectedValues());
    return this.options().filter((o) => vals.has(o.value));
  });

  protected readonly displayedChips = computed(() => {
    const list = this.selectedOptions();
    const limit = this.maxChips();
    return list.slice(0, limit);
  });

  protected readonly remainingCount = computed(() => {
    const total = this.selectedOptions().length;
    const limit = this.maxChips();
    return total > limit ? total - limit : 0;
  });

  protected readonly filteredOptions = computed(() => {
    const text = this.searchText().trim().toLowerCase();
    const all = this.options();
    if (!text) return all;
    return all.filter(
      (o) =>
        o.label.toLowerCase().includes(text) ||
        (o.description && o.description.toLowerCase().includes(text))
    );
  });

  private onChange: (value: any[]) => void = () => {};
  private onTouched: () => void = () => {};

  writeValue(value: any[]): void {
    this.selectedValues.set(Array.isArray(value) ? [...value] : []);
  }

  registerOnChange(fn: (value: any[]) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.isFormDisabled.set(isDisabled);
  }

  protected isSelected(value: any): boolean {
    return this.selectedValues().includes(value);
  }

  protected toggleOpen(): void {
    if (this.disabledState()) return;
    if (this.isOpen()) {
      this.close();
    } else {
      this.open();
    }
  }

  protected open(): void {
    if (this.disabledState()) return;
    const el = this.triggerEl()?.nativeElement;
    if (el) {
      this.overlayWidth.set(Math.round(el.getBoundingClientRect().width));
    }
    this.isOpen.set(true);
    this.searchText.set('');
  }

  protected close(): void {
    this.isOpen.set(false);
    this.searchText.set('');
    this.onTouched();
  }

  protected toggleOption(option: SelectOption): void {
    if (option.disabled || this.disabledState()) return;
    const current = [...this.selectedValues()];
    const index = current.indexOf(option.value);

    if (index >= 0) {
      current.splice(index, 1);
    } else {
      current.push(option.value);
    }

    this.updateValues(current);
  }

  protected removeOption(val: any, event: Event): void {
    event.stopPropagation();
    if (this.disabledState()) return;
    const current = this.selectedValues().filter((v) => v !== val);
    this.updateValues(current);
  }

  protected selectAll(): void {
    if (this.disabledState()) return;
    const allValues = this.filteredOptions()
      .filter((o) => !o.disabled)
      .map((o) => o.value);
    const combined = Array.from(new Set([...this.selectedValues(), ...allValues]));
    this.updateValues(combined);
  }

  protected deselectAll(): void {
    if (this.disabledState()) return;
    const filteredSet = new Set(this.filteredOptions().map((o) => o.value));
    const remaining = this.selectedValues().filter((v) => !filteredSet.has(v));
    this.updateValues(remaining);
  }

  protected clearAll(event: Event): void {
    event.stopPropagation();
    if (this.disabledState()) return;
    this.updateValues([]);
  }

  protected onSearchInput(event: Event): void {
    const val = (event.target as HTMLInputElement).value;
    this.searchText.set(val);
  }

  protected onKeydown(event: KeyboardEvent): void {
    if (this.disabledState()) return;

    if (event.key === 'Enter' || event.key === ' ') {
      event.preventDefault();
      this.toggleOpen();
    } else if (event.key === 'Escape' && this.isOpen()) {
      event.preventDefault();
      this.close();
    }
  }

  private updateValues(values: any[]): void {
    this.selectedValues.set(values);
    this.onChange(values);
    this.selectionChange.emit(values);
  }
}
