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
  selector: 'app-select',
  standalone: true,
  imports: [CommonModule, OverlayModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => SelectComponent),
      multi: true,
    },
  ],
  styles: [`
    :host {
      display: block;
      width: 100%;
    }

    .select-trigger {
      display: flex;
      align-items: center;
      justify-content: space-between;
      width: 100%;
      height: var(--control-height, 2.5rem);
      padding-inline: 0.75rem;
      background: var(--color-surface, #ffffff);
      color: var(--color-text, #232930);
      border: 1px solid var(--color-neutral-300, #c3c9cf);
      border-radius: var(--radius-sm, 0.25rem);
      font-size: var(--text-sm, 0.875rem);
      cursor: pointer;
      text-align: left;
      user-select: none;
      transition: border-color 0.15s, box-shadow 0.15s, background-color 0.15s;
    }

    .select-trigger:hover:not(:disabled) {
      border-color: var(--color-neutral-400, #9aa3ac);
    }

    .select-trigger:focus-visible,
    .select-trigger.expanded {
      border-color: var(--color-primary-600, #1673d0);
      box-shadow: var(--shadow-focus, 0 0 0 3px rgba(22, 115, 208, 0.35));
      outline: none;
    }

    .select-trigger:disabled {
      opacity: 0.55;
      cursor: not-allowed;
      background: var(--color-surface-muted, #f7f8f9);
    }

    .placeholder-text {
      color: var(--color-neutral-400, #9aa3ac);
    }

    .select-panel {
      width: 100%;
      background: var(--color-surface, #ffffff);
      border: 1px solid var(--color-border, #dde1e5);
      border-radius: var(--radius-md, 0.375rem);
      box-shadow: var(--shadow-popover, 0 8px 24px rgba(20, 24, 28, 0.14));
      max-height: 16rem;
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

    .action-icon {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      padding: 0.125rem;
      border-radius: var(--radius-xs, 0.125rem);
      color: var(--color-neutral-400, #9aa3ac);
      transition: color 0.15s;
    }

    .action-icon:hover {
      color: var(--color-neutral-700, #3f4851);
    }

    .chevron {
      transition: transform 0.2s ease;
      color: var(--color-neutral-500, #6f7a85);
    }

    .chevron.rotated {
      transform: rotate(180deg);
    }
  `],
  template: `
    <div class="relative w-full">
      <button
        #triggerBtn
        #trigger="cdkOverlayOrigin"
        cdkOverlayOrigin
        type="button"
        [id]="id()"
        [disabled]="disabledState()"
        [class.expanded]="isOpen()"
        class="select-trigger"
        aria-haspopup="listbox"
        [attr.aria-expanded]="isOpen()"
        [attr.aria-label]="ariaLabel() || placeholder()"
        (click)="toggleOpen()"
        (keydown)="onKeydown($event)"
      >
        <span class="truncate" [class.placeholder-text]="!selectedOption()">
          {{ selectedOption() ? selectedOption()!.label : placeholder() }}
        </span>

        <div class="flex items-center gap-1.5 shrink-0">
          @if (clearable() && selectedOption() && !disabledState()) {
            <span
              role="button"
              tabindex="0"
              class="action-icon"
              title="Limpiar"
              (click)="clearSelection($event)"
              (keydown.enter)="clearSelection($event)"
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
      </button>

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
        <div class="select-panel" role="listbox" tabindex="-1">
          <ul class="options-list">
            @for (opt of displayedOptions(); track opt.value; let i = $index) {
              <li
                role="option"
                [attr.aria-selected]="opt.value === selectedValue()"
                [attr.aria-disabled]="opt.disabled"
                [class.selected]="opt.value === selectedValue()"
                [class.highlighted]="i === focusedIndex()"
                [class.disabled]="opt.disabled"
                class="option-item"
                (click)="selectOption(opt)"
                (mouseenter)="focusedIndex.set(i)"
              >
                <div class="flex flex-col min-w-0">
                  <span class="truncate">{{ opt.label }}</span>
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
              <li class="empty-state">No hay opciones disponibles</li>
            }
          </ul>
        </div>
      </ng-template>
    </div>
  `,
})
export class SelectComponent implements ControlValueAccessor {
  readonly triggerBtn = viewChild<ElementRef<HTMLElement>>('triggerBtn');

  readonly options = input<readonly SelectOption[]>([]);
  readonly placeholder = input<string>('Seleccione una opción...');
  readonly disabled = input<boolean>(false);
  readonly clearable = input<boolean>(false);
  readonly id = input<string>('');
  readonly ariaLabel = input<string>('');
  readonly maxItems = input<number>(0);

  readonly value = input<any>(undefined);
  readonly selectionChange = output<any>();

  protected readonly positions = DROPDOWN_POSITIONS;
  protected readonly overlayWidth = signal<number | null>(null);
  protected readonly selectedValue = linkedSignal<any>(() => (this.value() !== undefined ? this.value() : null));
  protected readonly isOpen = signal<boolean>(false);
  protected readonly isFormDisabled = signal<boolean>(false);
  protected readonly focusedIndex = signal<number>(-1);

  protected readonly displayedOptions = computed(() => {
    const opts = this.options();
    const max = this.maxItems();
    return max > 0 ? opts.slice(0, max) : opts;
  });

  protected readonly disabledState = computed(() => this.disabled() || this.isFormDisabled());

  protected readonly selectedOption = computed(() => {
    const val = this.selectedValue();
    return this.options().find((o) => o.value === val) ?? null;
  });

  private onChange: (value: any) => void = () => {};
  private onTouched: () => void = () => {};

  writeValue(value: any): void {
    this.selectedValue.set(value);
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
    const el = this.triggerBtn()?.nativeElement;
    if (el) {
      this.overlayWidth.set(Math.round(el.getBoundingClientRect().width));
    }
    this.isOpen.set(true);
    const selectedIdx = this.options().findIndex((o) => o.value === this.selectedValue());
    this.focusedIndex.set(selectedIdx >= 0 ? selectedIdx : 0);
  }

  protected close(): void {
    this.isOpen.set(false);
    this.focusedIndex.set(-1);
    this.onTouched();
  }

  protected selectOption(option: SelectOption): void {
    if (option.disabled) return;
    this.selectedValue.set(option.value);
    this.onChange(option.value);
    this.selectionChange.emit(option.value);
    this.close();
  }

  protected clearSelection(event: Event): void {
    event.stopPropagation();
    if (this.disabledState()) return;
    this.selectedValue.set(null);
    this.onChange(null);
    this.selectionChange.emit(null);
  }

  protected onKeydown(event: KeyboardEvent): void {
    if (this.disabledState()) return;

    switch (event.key) {
      case 'Enter':
      case ' ':
        event.preventDefault();
        if (this.isOpen()) {
          const focused = this.displayedOptions()[this.focusedIndex()];
          if (focused) this.selectOption(focused);
        } else {
          this.open();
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
          this.close();
        }
        break;
    }
  }

  private navigateOptions(delta: number): void {
    const opts = this.displayedOptions();
    if (opts.length === 0) return;
    let nextIdx = this.focusedIndex() + delta;
    if (nextIdx < 0) nextIdx = opts.length - 1;
    if (nextIdx >= opts.length) nextIdx = 0;
    this.focusedIndex.set(nextIdx);
  }
}
