import { OverlayModule } from '@angular/cdk/overlay';
import { CommonModule } from '@angular/common';
import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  ViewChild,
  computed,
  forwardRef,
  input,
  linkedSignal,
  output,
  signal,
} from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';
import { formatDate, parseDateInput } from '../../core/date-format';
import { DROPDOWN_POSITIONS } from '../types';

interface CalendarDay {
  date: Date;
  isoString: string; // YYYY-MM-DD
  dayNumber: number;
  isCurrentMonth: boolean;
  isSelected: boolean;
  isToday: boolean;
  isDisabled: boolean;
}

@Component({
  selector: 'app-date-picker',
  standalone: true,
  imports: [CommonModule, OverlayModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => DatePickerComponent),
      multi: true,
    },
  ],
  styles: [`
    :host {
      display: block;
      width: 100%;
    }

    .date-picker-wrap {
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
      background: transparent;
      border: none;
      outline: none;
      font-size: var(--text-sm, 0.875rem);
      color: var(--color-text, #232930);
    }

    .native-input::placeholder {
      color: var(--color-neutral-400, #9aa3ac);
    }

    .calendar-panel {
      background: var(--color-surface, #ffffff);
      border: 1px solid var(--color-border, #dde1e5);
      border-radius: var(--radius-md, 0.375rem);
      box-shadow: var(--shadow-popover, 0 8px 24px rgba(20, 24, 28, 0.14));
      padding: 0.75rem;
      width: 18rem;
      z-index: 1000;
      box-sizing: border-box;
    }

    .calendar-header {
      display: flex;
      align-items: center;
      justify-content: space-between;
      margin-bottom: 0.75rem;
    }

    .header-title {
      font-weight: 600;
      font-size: var(--text-sm, 0.875rem);
      color: var(--color-text, #232930);
    }

    .nav-btn {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      width: 1.75rem;
      height: 1.75rem;
      border-radius: var(--radius-sm, 0.25rem);
      border: 1px solid var(--color-border, #dde1e5);
      background: var(--color-surface, #ffffff);
      color: var(--color-neutral-700, #3f4851);
      cursor: pointer;
      transition: background-color 0.15s;
    }

    .nav-btn:hover {
      background: var(--color-surface-muted, #f7f8f9);
    }

    .weekdays-grid {
      display: grid;
      grid-template-columns: repeat(7, 1fr);
      text-align: center;
      font-size: var(--text-xs, 0.75rem);
      font-weight: 600;
      color: var(--color-text-muted, #6f7a85);
      margin-bottom: 0.375rem;
    }

    .days-grid {
      display: grid;
      grid-template-columns: repeat(7, 1fr);
      gap: 0.125rem;
    }

    .day-cell {
      display: flex;
      align-items: center;
      justify-content: center;
      height: 2rem;
      border-radius: var(--radius-sm, 0.25rem);
      font-size: var(--text-xs, 0.75rem);
      cursor: pointer;
      user-select: none;
      transition: background-color 0.1s, color 0.1s;
      color: var(--color-text, #232930);
    }

    .day-cell:hover:not(.disabled):not(.selected) {
      background: var(--color-primary-50, #eff6ff);
    }

    .day-cell.other-month {
      color: var(--color-neutral-400, #9aa3ac);
    }

    .day-cell.today {
      border: 1px solid var(--color-primary-600, #1673d0);
    }

    .day-cell.selected {
      background: var(--color-primary-600, #1673d0);
      color: #ffffff;
      font-weight: 600;
    }

    .day-cell.disabled {
      opacity: 0.35;
      cursor: not-allowed;
    }

    .calendar-footer {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-top: 0.75rem;
      padding-top: 0.5rem;
      border-top: 1px solid var(--color-border, #dde1e5);
      font-size: var(--text-xs, 0.75rem);
    }

    .footer-btn {
      color: var(--color-primary-600, #1673d0);
      background: none;
      border: none;
      font-weight: 500;
      cursor: pointer;
      padding: 0.25rem 0.375rem;
      border-radius: var(--radius-xs, 0.125rem);
    }

    .footer-btn:hover {
      background: var(--color-primary-50, #eff6ff);
    }

    .icon-btn {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      padding: 0.125rem;
      border-radius: var(--radius-xs, 0.125rem);
      color: var(--color-neutral-400, #9aa3ac);
      cursor: pointer;
      transition: color 0.15s;
    }

    .icon-btn:hover {
      color: var(--color-neutral-700, #3f4851);
    }
  `],
  template: `
    <div class="date-picker-wrap">
      <div
        #trigger="cdkOverlayOrigin"
        cdkOverlayOrigin
        class="input-box"
        [class.focused]="isOpen()"
        [class.disabled]="disabledState()"
      >
        <input
          #inputEl
          type="text"
          class="native-input"
          [id]="id()"
          [value]="inputText()"
          [placeholder]="placeholder()"
          [disabled]="disabledState()"
          (input)="onManualInput($event)"
          (blur)="handleBlur()"
          (keydown.enter)="toggleOpen()"
          (keydown.escape)="close()"
        />

        <div class="flex items-center gap-1 shrink-0 ml-1">
          @if (clearable() && selectedDate() && !disabledState()) {
            <span
              role="button"
              tabindex="0"
              class="icon-btn"
              title="Limpiar fecha"
              (click)="clearDate($event)"
            >
              <svg xmlns="http://www.w3.org/2000/svg" class="size-4" viewBox="0 0 20 20" fill="currentColor">
                <path fill-rule="evenodd" d="M4.293 4.293a1 1 0 011.414 0L10 8.586l4.293-4.293a1 1 0 111.414 1.414L11.414 10l4.293 4.293a1 1 0 01-1.414 1.414L10 11.414l-4.293 4.293a1 1 0 01-1.414-1.414L8.586 10 4.293 5.707a1 1 0 010-1.414z" clip-rule="evenodd" />
              </svg>
            </span>
          }

          <span class="icon-btn" (click)="toggleOpen()">
            <svg xmlns="http://www.w3.org/2000/svg" class="size-4" viewBox="0 0 20 20" fill="currentColor">
              <path fill-rule="evenodd" d="M6 2a1 1 0 00-1 1v1H4a2 2 0 00-2 2v10a2 2 0 002 2h12a2 2 0 002-2V6a2 2 0 00-2-2h-1V3a1 1 0 10-2 0v1H7V3a1 1 0 00-1-1zm0 5a1 1 0 000 2h8a1 1 0 100-2H6z" clip-rule="evenodd" />
            </svg>
          </span>
        </div>
      </div>

      <ng-template
        cdkConnectedOverlay
        [cdkConnectedOverlayOrigin]="trigger"
        [cdkConnectedOverlayOpen]="isOpen()"
        [cdkConnectedOverlayHasBackdrop]="true"
        cdkConnectedOverlayBackdropClass="cdk-overlay-transparent-backdrop"
        [cdkConnectedOverlayPositions]="positions"
        (backdropClick)="close()"
        (detach)="close()"
      >
        <div class="calendar-panel" role="dialog" aria-modal="true">
          <div class="calendar-header">
            <button type="button" class="nav-btn" (click)="prevMonth()" title="Mes anterior">
              ‹
            </button>
            <span class="header-title">{{ currentMonthLabel() }}</span>
            <button type="button" class="nav-btn" (click)="nextMonth()" title="Mes siguiente">
              ›
            </button>
          </div>

          <div class="weekdays-grid">
            @for (w of weekdays; track w) {
              <span>{{ w }}</span>
            }
          </div>

          <div class="days-grid">
            @for (day of calendarDays(); track day.isoString) {
              <div
                class="day-cell"
                [class.other-month]="!day.isCurrentMonth"
                [class.selected]="day.isSelected"
                [class.today]="day.isToday"
                [class.disabled]="day.isDisabled"
                (click)="selectDay(day)"
              >
                {{ day.dayNumber }}
              </div>
            }
          </div>

          <div class="calendar-footer">
            <button type="button" class="footer-btn" (click)="selectToday()">Hoy</button>
            <button type="button" class="footer-btn" (click)="clearDate($event)">Limpiar</button>
          </div>
        </div>
      </ng-template>
    </div>
  `,
})
export class DatePickerComponent implements ControlValueAccessor {
  readonly placeholder = input<string>('DD/MM/YYYY');
  readonly min = input<string | null>(null);
  readonly max = input<string | null>(null);
  readonly disabled = input<boolean>(false);
  readonly clearable = input<boolean>(true);
  readonly id = input<string>('');

  readonly value = input<string | null | undefined>(undefined);
  readonly dateChange = output<string | null>();

  protected readonly positions = DROPDOWN_POSITIONS;

  protected readonly selectedDate = linkedSignal<string | null>(() => {
    const val = this.value();
    if (!val) return null;
    const match = /^(\d{4}-\d{2}-\d{2})/.exec(val.trim());
    return match ? match[1] : null;
  });
  protected readonly inputText = linkedSignal<string>(() => {
    const iso = this.selectedDate();
    return iso ? formatDate(iso) : '';
  });
  protected readonly isOpen = signal<boolean>(false);
  protected readonly isFormDisabled = signal<boolean>(false);
  protected readonly viewDate = signal<Date>(new Date());

  protected readonly disabledState = computed(() => this.disabled() || this.isFormDisabled());

  protected readonly weekdays = ['Do', 'Lu', 'Ma', 'Mi', 'Ju', 'Vi', 'Sá'];

  private readonly monthNames = [
    'Enero', 'Febrero', 'Marzo', 'Abril', 'Mayo', 'Junio',
    'Julio', 'Agosto', 'Septiembre', 'Octubre', 'Noviembre', 'Diciembre',
  ];

  protected readonly currentMonthLabel = computed(() => {
    const d = this.viewDate();
    return `${this.monthNames[d.getMonth()]} ${d.getFullYear()}`;
  });

  protected readonly calendarDays = computed(() => {
    const view = this.viewDate();
    const year = view.getFullYear();
    const month = view.getMonth();

    const selectedIso = this.selectedDate();
    const todayIso = this.toIso(new Date());

    const firstDayIndex = new Date(year, month, 1).getDay();
    const lastDayOfMonth = new Date(year, month + 1, 0).getDate();
    const lastDayOfPrevMonth = new Date(year, month, 0).getDate();

    const days: CalendarDay[] = [];

    // Preceding days from previous month
    for (let i = firstDayIndex - 1; i >= 0; i--) {
      const d = new Date(year, month - 1, lastDayOfPrevMonth - i);
      const iso = this.toIso(d);
      days.push({
        date: d,
        isoString: iso,
        dayNumber: d.getDate(),
        isCurrentMonth: false,
        isSelected: iso === selectedIso,
        isToday: iso === todayIso,
        isDisabled: this.isDateDisabled(iso),
      });
    }

    // Days in current month
    for (let i = 1; i <= lastDayOfMonth; i++) {
      const d = new Date(year, month, i);
      const iso = this.toIso(d);
      days.push({
        date: d,
        isoString: iso,
        dayNumber: i,
        isCurrentMonth: true,
        isSelected: iso === selectedIso,
        isToday: iso === todayIso,
        isDisabled: this.isDateDisabled(iso),
      });
    }

    // Succeeding days to complete 6 rows (42 days)
    const remaining = 42 - days.length;
    for (let i = 1; i <= remaining; i++) {
      const d = new Date(year, month + 1, i);
      const iso = this.toIso(d);
      days.push({
        date: d,
        isoString: iso,
        dayNumber: i,
        isCurrentMonth: false,
        isSelected: iso === selectedIso,
        isToday: iso === todayIso,
        isDisabled: this.isDateDisabled(iso),
      });
    }

    return days;
  });

  private onChange: (value: string | null) => void = () => {};
  protected onTouched: () => void = () => {};

  writeValue(value: string | null): void {
    if (value && /^\d{4}-\d{2}-\d{2}/.test(value.trim())) {
      const iso = value.trim().substring(0, 10);
      this.selectedDate.set(iso);
      const parts = iso.split('-').map(Number);
      this.viewDate.set(new Date(parts[0], parts[1] - 1, parts[2]));
    } else {
      this.selectedDate.set(null);
    }
  }

  registerOnChange(fn: (value: string | null) => void): void {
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
    if (this.selectedDate()) {
      const parts = this.selectedDate()!.split('-').map(Number);
      this.viewDate.set(new Date(parts[0], parts[1] - 1, parts[2]));
    } else {
      this.viewDate.set(new Date());
    }
    this.isOpen.set(true);
  }

  protected close(): void {
    this.isOpen.set(false);
    this.onTouched();
  }

  protected prevMonth(): void {
    const current = this.viewDate();
    this.viewDate.set(new Date(current.getFullYear(), current.getMonth() - 1, 1));
  }

  protected nextMonth(): void {
    const current = this.viewDate();
    this.viewDate.set(new Date(current.getFullYear(), current.getMonth() + 1, 1));
  }

  protected selectDay(day: CalendarDay): void {
    if (day.isDisabled) return;
    this.applyDate(day.isoString);
    this.close();
  }

  protected selectToday(): void {
    const today = this.toIso(new Date());
    if (!this.isDateDisabled(today)) {
      this.applyDate(today);
      this.close();
    }
  }

  protected clearDate(event?: Event): void {
    event?.stopPropagation();
    if (this.disabledState()) return;
    this.applyDate(null);
    this.close();
  }

  protected onManualInput(event: Event): void {
    const raw = (event.target as HTMLInputElement).value;
    this.inputText.set(raw);
    const trimmed = raw.trim();
    if (trimmed === '') {
      this.applyDate(null);
      return;
    }
    const iso = parseDateInput(trimmed);
    if (iso && !this.isDateDisabled(iso)) {
      this.applyDate(iso);
    }
  }

  protected handleBlur(): void {
    const iso = this.selectedDate();
    this.inputText.set(iso ? formatDate(iso) : '');
    this.onTouched();
  }

  private applyDate(iso: string | null): void {
    this.selectedDate.set(iso);
    this.inputText.set(iso ? formatDate(iso) : '');
    if (iso) {
      const parts = iso.split('-').map(Number);
      this.viewDate.set(new Date(parts[0], parts[1] - 1, parts[2]));
    }
    this.onChange(iso);
    this.dateChange.emit(iso);
  }

  private isDateDisabled(iso: string): boolean {
    const minVal = this.min();
    const maxVal = this.max();
    if (minVal && iso < minVal) return true;
    if (maxVal && iso > maxVal) return true;
    return false;
  }

  private toIso(date: Date): string {
    const y = date.getFullYear();
    const m = String(date.getMonth() + 1).padStart(2, '0');
    const d = String(date.getDate()).padStart(2, '0');
    return `${y}-${m}-${d}`;
  }
}
