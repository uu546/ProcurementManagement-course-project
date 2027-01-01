import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { BehaviorSubject } from 'rxjs';
import { environment } from '../../../../environments/environment.development';
import { ApiError } from '../../../core/api/api-error';
import { BacktestOutput } from '../models/backtest-output';
import { ForecastOutput } from '../models/forecast-output';

/** Сервис прогноза потребностей: состояние на BehaviorSubject. */
@Injectable({ providedIn: 'root' })
export class ForecastService {
  private readonly http = inject(HttpClient);
  private readonly forecastSubject = new BehaviorSubject<ForecastOutput | null>(null);
  private readonly loadingSubject = new BehaviorSubject<boolean>(false);
  private readonly errorSubject = new BehaviorSubject<string | null>(null);
  private readonly insufficientSubject = new BehaviorSubject<boolean>(false);
  private readonly backtestSubject = new BehaviorSubject<BacktestOutput | null>(null);
  private readonly backtestLoadingSubject = new BehaviorSubject<boolean>(false);
  private readonly backtestErrorSubject = new BehaviorSubject<string | null>(null);

  readonly forecast$ = this.forecastSubject.asObservable();
  readonly loading$ = this.loadingSubject.asObservable();
  readonly error$ = this.errorSubject.asObservable();
  readonly insufficient$ = this.insufficientSubject.asObservable();
  readonly backtest$ = this.backtestSubject.asObservable();
  readonly backtestLoading$ = this.backtestLoadingSubject.asObservable();
  readonly backtestError$ = this.backtestErrorSubject.asObservable();

  loadForecast(productId: number): void {
    this.loadingSubject.next(true);
    this.errorSubject.next(null);
    this.insufficientSubject.next(false);

    this.http.get<ForecastOutput>(`${environment.apiBaseUrl}/api/forecast/${productId}`).subscribe({
      next: (forecast) => {
        this.forecastSubject.next(forecast);
        this.loadingSubject.next(false);
      },
      error: (err: ApiError) => {
        this.forecastSubject.next(null);
        this.insufficientSubject.next(err.status === 400 && err.message.includes('недостаточно исторических данных'));
        this.errorSubject.next(err.message);
        this.loadingSubject.next(false);
      },
    });
  }

  clearForecast(): void {
    this.forecastSubject.next(null);
    this.errorSubject.next(null);
    this.insufficientSubject.next(false);
  }

  loadBacktest(tailLength = 3): void {
    this.backtestLoadingSubject.next(true);
    this.backtestErrorSubject.next(null);
    const params = new HttpParams().set('tailLength', tailLength);

    this.http.get<BacktestOutput>(`${environment.apiBaseUrl}/api/forecast/backtest`, { params }).subscribe({
      next: (backtest) => {
        this.backtestSubject.next(backtest);
        this.backtestLoadingSubject.next(false);
      },
      error: (err: ApiError) => {
        this.backtestSubject.next(null);
        this.backtestErrorSubject.next(err.message);
        this.backtestLoadingSubject.next(false);
      },
    });
  }
}
