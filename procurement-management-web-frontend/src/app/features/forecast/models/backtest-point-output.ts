/** Точка бэктеста: факт против прогноза. */
export interface BacktestPointOutput {
  year: number;
  month: number;
  actual: number;
  predicted: number;
  absoluteError: number;
}
