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
import { ControlValueAccessor, FormsModule, NG_VALUE_ACCESSOR } from '@angular/forms';
import { SelectOption, DROPDOWN_POSITIONS } from '../types';

@Component({
  selector: 'app-autocomplete',
  standalone: true,
  imports: [CommonModule, FormsModule, OverlayModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => AutocompleteComponent),
      multi: true,
    },
  ],
  styles: [`
    :host {
      display: block;
      width: 100%;
    }

    .autocomplete-wrap {
      position: relative;
      width: 100%;
    }

    .input-box {
      display: flex;
      align-items: center;
      width: 100%;
      height: var(--control-height, 2.5rem);
      padding-inline: 0.75rem;
      background: var(--color-surface, #ffffff);
      border: 1px solid var(--color-neutral-300, #c3c9cf);
      border-radius: var(--radius-sm, 0.25rem);
      transition: border-color 0.15s, box-shadow 0.15s;
    }

    .input-box:hover:not(.disabled) {
      border-color: var(--color-neutral-400, #9aa3ac);
    }

    .input-box.focused {
      border-color: var(--color-primary-600, #1673d0);
      box-shadow: var(--shadow-focus, 0 0 0 3px rgba(22, 115, 208, 0.35));
    }

    .input-box.disabled {
      opacity: 0.55;
      cursor: not-allowed;
      background: var(--color-surface-muted, #f7f8f9);
    }

    .native-input {
      width: 100%;
      height: 100%;
      padding: 0;
      margin: 0;
      background: transparent;
      border: none !important;
      outline: none !important;
      box-shadow: none !important;
      font-size: var(--text-sm, 0.875rem);
      color: var(--color-text, #232930);
      cursor: text;
    }

    .native-input:focus,
    .native-input:focus-visible {
      border: none !important;
      outline: none !important;
      box-shadow: none !important;
    }

    .native-input::placeholder {
      color: var(--color-neutral-400, #9aa3ac);
    }

    .native-input:disabled {
      cursor: not-allowed;
    }

    .panel {
      width: 100%;
      min-width: 100%;
      background: var(--color-surface, #ffffff);
      border: 1px solid var(--color-border, #dde1e5);
      border-radius: var(--radius-md, 0.375rem);
      box-shadow: var(--shadow-popover, 0 8px 24px rgba(20, 24, 28, 0.14));
      max-height: 22rem;
      overflow-y: auto;
      z-index: 1000;
      box-sizing: border-box;
    }

    .options-list {
      list-style: none;
      margin: 0;
      padding: 0.25rem 0;
    }

    .option-item {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: 0.5rem;
      padding: 0.5rem 0.75rem;
      font-size: var(--text-sm, 0.875rem);
      color: var(--color-text, #232930);
      cursor: pointer;
      transition: background-color 0.1s;
    }

    .option-item:hover:not(.disabled),
    .option-item.highlighted:not(.disabled) {
      background: var(--color-primary-50, #eff6ff);
    }

    .option-item.selected {
      background: var(--color-primary-100, #dbeafe);
      color: var(--color-primary-800, #124c8a);
      font-weight: 600;
    }

    .option-item.disabled {
      opacity: 0.45;
      cursor: not-allowed;
    }

    .option-desc {
      font-size: var(--text-xs, 0.75rem);
      color: var(--color-text-muted, #6f7a85);
    }

    .empty-state {
      padding: 0.75rem;
      text-align: center;
      font-size: var(--text-sm, 0.875rem);
      color: var(--color-text-muted, #6f7a85);
    }

    .icon-btn {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      padding: 0.125rem;
      border-radius: var(--radius-xs, 0.125rem);
      color: var(--color-neutral-400, #9aa3ac);
      cursor: pointer;
      transition: color 0.15s, transform 0.15s;
    }

    .icon-btn:hover {
      color: var(--color-neutral-700, #3f4851);
    }
  `],
  template: `
    <div class="autocomplete-wrap">
      <div
        #triggerEl
        #trigger="cdkOverlayOrigin"
        cdkOverlayOrigin
        class="input-box"
        [class.focused]="isFocused() || isOpen()"
        [class.disabled]="disabledState()"
        (click)="onBoxClick()"
      >
        <input
          #inputEl
          type="text"
          class="native-input border-0 bg-transparent p-0 shadow-none outline-none ring-0 focus:border-0 focus:shadow-none focus:outline-none focus:ring-0 focus-visible:shadow-none focus-visible:outline-none focus-visible:ring-0"
          [id]="id()"
          [value]="queryText()"
          [placeholder]="placeholder()"
          [disabled]="disabledState()"
          (input)="onInput($event)"
          (focus)="onFocus()"
          (blur)="onBlur()"
          (keydown)="onKeydown($event)"
          role="combobox"
          aria-autocomplete="list"
          [attr.aria-expanded]="isOpen()"
        />

        <div class="flex items-center gap-1 shrink-0 ml-1">
          @if (clearable() && queryText() && !disabledState()) {
            <span
              role="button"
              tabindex="0"
              class="icon-btn"
              title="Limpiar"
              (click)="clearQuery($event)"
              (keydown.enter)="clearQuery($event)"
            >
              <svg xmlns="http://www.w3.org/2000/svg" class="size-4" viewBox="0 0 20 20" fill="currentColor">
                <path fill-rule="evenodd" d="M4.293 4.293a1 1 0 011.414 0L10 8.586l4.293-4.293a1 1 0 111.414 1.414L11.414 10l4.293 4.293a1 1 0 01-1.414 1.414L10 11.414l-4.293 4.293a1 1 0 01-1.414-1.414L8.586 10 4.293 5.707a1 1 0 010-1.414z" clip-rule="evenodd" />
              </svg>
            </span>
          }

          <span
            class="icon-btn transition-transform duration-150"
            [class.rotate-180]="isOpen()"
            (click)="toggleDropdown($event)"
            title="Opciones"
          >
            <svg xmlns="http://www.w3.org/2000/svg" class="size-4" viewBox="0 0 20 20" fill="currentColor">
              <path fill-rule="evenodd" d="M5.293 7.293a1 1 0 011.414 0L10 10.586l3.293-3.293a1 1 0 111.414 1.414l-4 4a1 1 0 01-1.414 0l-4-4a1 1 0 010-1.414z" clip-rule="evenodd" />
            </svg>
          </span>
        </div>
      </div>

      <ng-template
        cdkConnectedOverlay
        [cdkConnectedOverlayOrigin]="trigger"
        [cdkConnectedOverlayOpen]="isOpen()"
        [cdkConnectedOverlayPositions]="positions"
        [cdkConnectedOverlayWidth]="overlayWidth() ?? 'auto'"
        (overlayOutsideClick)="close()"
        (detach)="close()"
      >
        <div class="panel" role="listbox" tabindex="-1">
          <ul class="options-list">
            @for (opt of filteredOptions(); track opt.value; let i = $index) {
              <li
                role="option"
                [attr.aria-selected]="opt.value === selectedValue()"
                [attr.aria-disabled]="opt.disabled"
                [class.selected]="opt.value === selectedValue()"
                [class.highlighted]="i === focusedIndex()"
                [class.disabled]="opt.disabled"
                class="option-item"
                (mousedown)="$event.preventDefault(); selectOption(opt)"
                (mouseenter)="focusedIndex.set(i)"
              >
                <div class="flex flex-col min-w-0">
                  <span class="truncate" [title]="opt.label">{{ opt.label }}</span>
                  @if (opt.description) {
                    <span class="option-desc truncate">{{ opt.description }}</span>
                  }
                </div>

                @if (opt.value === selectedValue()) {
                  <svg xmlns="http://www.w3.org/2000/svg" class="size-4 shrink-0 text-primary-600" viewBox="0 0 20 20" fill="currentColor">
                    <path fill-rule="evenodd" d="M16.707 5.293a1 1 0 010 1.414l-8 8a1 1 0 01-1.414 0l-4-4a1 1 0 011.414-1.414L8 12.586l7.293-7.293a1 1 0 011.414 0z" clip-rule="evenodd" />
                  </svg>
                }
              </li>
            } @empty {
              <li class="empty-state">
                {{ loading() ? 'Buscando…' : 'No se encontraron resultados' }}
              </li>
            }
          </ul>
        </div>
      </ng-template>
    </div>
  `,
})
export class AutocompleteComponent implements ControlValueAccessor {
  readonly triggerEl = viewChild<ElementRef<HTMLElement>>('triggerEl');
  readonly inputRef = viewChild<ElementRef<HTMLInputElement>>('inputEl');

  readonly options = input<readonly SelectOption[]>([]);
  readonly placeholder = input<string>('Buscar...');
  readonly disabled = input<boolean>(false);
  readonly clearable = input<boolean>(true);
  readonly id = input<string>('');
  readonly filterFn = input<((query: string, option: SelectOption) => boolean) | null>(null);
  readonly maxItems = input<number>(10);
  readonly loading = input<boolean>(false);

  readonly value = input<any>(undefined);
  readonly queryChange = output<string>();
  readonly selectionChange = output<any>();

  protected readonly positions = DROPDOWN_POSITIONS;
  protected readonly overlayWidth = signal<number | null>(null);
  protected readonly selectedValue = linkedSignal<any>(() => (this.value() !== undefined ? this.value() : null));
  protected readonly queryText = linkedSignal<{ options: readonly SelectOption[]; selected: any }, string>({
    source: () => ({ options: this.options(), selected: this.selectedValue() }),
    computation: ({ options, selected }, previous) => {
      if (selected !== null && selected !== undefined) {
        const matched = options.find((o) => o.value === selected);
        if (matched) return matched.label;
        return previous?.value ?? '';
      }
      if (previous && previous.source.selected === selected) {
        return previous.value;
      }
      return '';
    },
  });
  protected readonly isOpen = signal<boolean>(false);
  protected readonly isFocused = signal<boolean>(false);
  protected readonly isFormDisabled = signal<boolean>(false);
  protected readonly focusedIndex = signal<number>(-1);

  protected readonly disabledState = computed(() => this.disabled() || this.isFormDisabled());

  protected readonly filteredOptions = computed(() => {
    const q = this.queryText().trim();
    const all = this.options();
    const max = this.maxItems();
    const matched = all.find((o) => o.value === this.selectedValue());

    let result: readonly SelectOption[];
    if (!q || (matched && q.toLowerCase() === matched.label.trim().toLowerCase())) {
      result = all;
    } else {
      const custom = this.filterFn();
      if (custom) {
        result = all.filter((opt) => custom(q, opt));
      } else {
        const normQ = this.normalize(q);
        result = all.filter(
          (opt) =>
            this.normalize(opt.label).includes(normQ) ||
            (opt.description && this.normalize(opt.description).includes(normQ)),
        );
      }
    }

    return max > 0 ? result.slice(0, max) : result;
  });

  private onChange: (value: any) => void = () => {};
  private onTouched: () => void = () => {};

  writeValue(value: any): void {
    this.selectedValue.set(value);
    const matched = this.options().find((o) => o.value === value);
    this.queryText.set(matched ? matched.label : '');
  }

  registerOnChange(fn: (value: any) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.isFormDisabled.set(isDisabled);
  }

  protected onBoxClick(): void {
    if (this.disabledState()) return;
    const input = this.inputRef()?.nativeElement;
    if (input && document.activeElement !== input) {
      input.focus();
    }
  }

  protected open(): void {
    if (this.disabledState()) return;
    const el = this.triggerEl()?.nativeElement;
    if (el) {
      this.overlayWidth.set(Math.round(el.getBoundingClientRect().width));
    }
    this.isOpen.set(true);
  }

  protected onInput(event: Event): void {
    const text = (event.target as HTMLInputElement).value;
    this.queryText.set(text);
    this.queryChange.emit(text);
    this.focusedIndex.set(0);
    if (!this.isOpen()) {
      this.open();
    }
  }

  protected onFocus(): void {
    this.isFocused.set(true);
    this.open();
  }

  protected onBlur(): void {
    this.isFocused.set(false);
    this.onTouched();
  }

  protected toggleDropdown(event?: Event): void {
    event?.stopPropagation();
    if (this.disabledState()) return;
    if (this.isOpen()) {
      this.close();
    } else {
      this.open();
      this.inputRef()?.nativeElement.focus();
    }
  }

  protected close(): void {
    this.isOpen.set(false);
    this.focusedIndex.set(-1);
    if (!this.queryText().trim()) {
      if (this.selectedValue() !== null && this.selectedValue() !== undefined) {
        this.selectedValue.set(null);
        this.onChange(null);
        this.selectionChange.emit(null);
      }
    } else {
      this.resetQueryToSelected();
    }
  }

  private resetQueryToSelected(): void {
    if (this.selectedValue() === null || this.selectedValue() === undefined) {
      this.queryText.set('');
    } else {
      const matched = this.options().find((o) => o.value === this.selectedValue());
      if (matched) {
        this.queryText.set(matched.label);
      }
    }
  }

  protected selectOption(option: SelectOption): void {
    if (option.disabled) return;
    this.selectedValue.set(option.value);
    this.queryText.set(option.label);
    this.onChange(option.value);
    this.selectionChange.emit(option.value);
    this.close();
  }

  protected clearQuery(event: Event): void {
    event.stopPropagation();
    if (this.disabledState()) return;
    this.queryText.set('');
    this.selectedValue.set(null);
    this.onChange(null);
    this.selectionChange.emit(null);
    this.queryChange.emit('');
    this.close();
  }

  protected onKeydown(event: KeyboardEvent): void {
    if (this.disabledState()) return;

    const opts = this.filteredOptions();

    switch (event.key) {
      case 'Enter':
        if (this.isOpen() && this.focusedIndex() >= 0 && this.focusedIndex() < opts.length) {
          event.preventDefault();
          this.selectOption(opts[this.focusedIndex()]);
        }
        break;

      case 'ArrowDown':
        event.preventDefault();
        if (!this.isOpen()) {
          this.open();
        } else {
          this.navigateOptions(1);
        }
        break;

      case 'ArrowUp':
        event.preventDefault();
        if (!this.isOpen()) {
          this.open();
        } else {
          this.navigateOptions(-1);
        }
        break;

      case 'Escape':
        if (this.isOpen()) {
          event.preventDefault();
          this.close();
        }
        break;

      case 'Tab':
        if (this.isOpen()) {
          if (this.focusedIndex() >= 0 && this.focusedIndex() < opts.length) {
            this.selectOption(opts[this.focusedIndex()]);
          } else {
            this.close();
          }
        }
        break;
    }
  }

  private navigateOptions(delta: number): void {
    const opts = this.filteredOptions();
    if (opts.length === 0) return;
    let nextIdx = this.focusedIndex() + delta;
    if (nextIdx < 0) nextIdx = opts.length - 1;
    if (nextIdx >= opts.length) nextIdx = 0;
    this.focusedIndex.set(nextIdx);
  }

  private normalize(str: string): string {
    return str
      .normalize('NFD')
      .replace(/[\u0300-\u036f]/g, '')
      .toLowerCase();
  }
}
