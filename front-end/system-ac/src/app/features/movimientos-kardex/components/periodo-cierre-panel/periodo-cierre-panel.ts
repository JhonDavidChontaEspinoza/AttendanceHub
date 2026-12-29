import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';

@Component({
  selector: 'app-periodo-cierre-panel',
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './periodo-cierre-panel.html',
})
export class PeriodoCierrePanel {
  readonly year = input.required<number>();
  readonly month = input.required<number>();
  readonly error = input('');
  readonly message = input('');

  readonly yearChange = output<number>();
  readonly monthChange = output<number>();
  readonly closeRequested = output<void>();

  protected onYearInput(event: Event): void {
    this.yearChange.emit(Number((event.target as HTMLInputElement).value));
  }

  protected onMonthInput(event: Event): void {
    this.monthChange.emit(Number((event.target as HTMLInputElement).value));
  }
}
