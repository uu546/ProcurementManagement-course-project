import { BacktestPointOutput } from './backtest-point-output';

/**
 * Результат проверки прогноза одного ряда.
 */
export interface BacktestSeriesOutput {
  departmentCode: string;
  productCode: string;
  trainObservations: number;
  meanAbsoluteError: number;
  points: BacktestPointOutput[];
}
