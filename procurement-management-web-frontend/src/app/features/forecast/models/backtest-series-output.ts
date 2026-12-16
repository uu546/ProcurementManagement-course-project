import { BacktestPointOutput } from './backtest-point-output';

/** Метрики бэктеста одного ряда. */
export interface BacktestSeriesOutput {
  departmentCode: string;
  productCode: string;
  trainObservations: number;
  mae: number;
  rmse: number;
  mapePercent: number;
  points: BacktestPointOutput[];
}
