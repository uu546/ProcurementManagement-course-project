import { ForecastHistoryPointOutput } from './forecast-history-point-output';

/** Выходная модель прогноза потребностей в закупках. */
export interface ForecastOutput {
  departmentCode: string;
  departmentName: string;
  productId: number;
  productCode: string;
  productName: string;
  currentPrice: number;
  forecastYear: number;
  forecastMonth: number;
  forecastQuantity: number;
  estimatedCost: number;
  history: ForecastHistoryPointOutput[];
}
