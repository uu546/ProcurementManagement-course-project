import { Component, computed, input } from '@angular/core';
import { ForecastHistoryPointOutput } from '../../models/forecast-history-point-output';
import { monthName } from '../../models/forecast-months';

interface HistoryRow {
  year: number;
  month: string;
  quantity: number;
  share: number;
  recent: boolean;
}

@Component({
  imports: [],
  selector: 'app-forecast-history-table',
  styleUrl: './forecast-history-table.component.scss',
  templateUrl: './forecast-history-table.component.html',
})
export class ForecastHistoryTableComponent {
  readonly history = input.required<ForecastHistoryPointOutput[]>();
  protected readonly rows = computed<HistoryRow[]>(() => {
    const history = this.history();
    const max = history.reduce((value, point) => Math.max(value, point.quantity), 0) || 1;
    return history.map((point, index) => ({
      year: point.year,
      month: monthName(point.month),
      quantity: point.quantity,
      share: Math.round((point.quantity / max) * 100),
      recent: index >= history.length - 5,
    }));
  });
  protected readonly average = computed(() => {
    const history = this.history();
    return history.length
      ? Math.round((history.reduce((sum, point) => sum + point.quantity, 0) / history.length) * 10) / 10
      : 0;
  });
  protected readonly minimum = computed(() =>
    this.history().length ? Math.min(...this.history().map((p) => p.quantity)) : 0,
  );
  protected readonly maximum = computed(() =>
    this.history().length ? Math.max(...this.history().map((p) => p.quantity)) : 0,
  );
  protected readonly observations = computed(() => this.history().length);
}
