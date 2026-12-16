import { BacktestSeriesOutput } from './backtest-series-output';

/** Результат бэктеста SSA по всем рядам истории. */
export interface BacktestOutput {
  windowSize: number;
  seriesLength: number;
  holdout: number;
  evaluatedSeries: number;
  skippedSeries: number;
  aggregateMae: number;
  aggregateRmse: number;
  aggregateMapePercent: number;
  series: BacktestSeriesOutput[];
}
