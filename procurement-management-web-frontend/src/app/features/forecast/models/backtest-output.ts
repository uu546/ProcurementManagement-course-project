import { BacktestSeriesOutput } from './backtest-series-output';

/**
 * Результат проверки прогноза на фактических данных истории.
 */
 export interface BacktestOutput {
tailLength: number;
evaluatedSeries: number;
skippedSeries: number;
series: BacktestSeriesOutput[];
}
