import { Component, computed, input } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { ForecastOutput } from '../../models/forecast-output';
import { monthName } from '../../models/forecast-months';

@Component({
  imports: [CurrencyPipe],
  selector: 'app-forecast-result',
  styleUrl: './forecast-result.component.scss',
  templateUrl: './forecast-result.component.html',
})
export class ForecastResultComponent {
  readonly forecast = input.required<ForecastOutput>();
  protected readonly periodLabel = computed(() =>
    `${monthName(this.forecast().forecastMonth)} ${this.forecast().forecastYear}`,
  );
}
