import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { BehaviorSubject } from 'rxjs';
import { environment } from '../../../../environments/environment.development';
import { ApiError } from '../../../core/api/api-error';
import { BacktestOutput } from '../models/backtest-output';
import { ForecastOutput } from '../models/forecast-output';
import { toSignal } from '@angular/core/rxjs-interop';

/** Сервис прогноза потребностей: состояние на BehaviorSubject. */
@Injectable({ providedIn: 'root' })
export class ForecastService {
  private readonly _http = inject(HttpClient);
  private readonly _forecastSubject$ = new BehaviorSubject<ForecastOutput | null>(null);
  private readonly _loadingSubject$ = new BehaviorSubject<boolean>(false);
  private readonly _errorSubject$ = new BehaviorSubject<string | null>(null);
  private readonly _insufficientSubject$ = new BehaviorSubject<boolean>(false);
  private readonly _backtestSubject$ = new BehaviorSubject<BacktestOutput | null>(null);
  private readonly _backtestLoadingSubject$ = new BehaviorSubject<boolean>(false);
  private readonly _backtestErrorSubject$ = new BehaviorSubject<string | null>(null);

  readonly forecast$ = this._forecastSubject$.asObservable();
  readonly loading$ = this._loadingSubject$.asObservable();
  readonly error$ = this._errorSubject$.asObservable();
  readonly insufficient$ = this._insufficientSubject$.asObservable();
  readonly backtest$ = this._backtestSubject$.asObservable();
  readonly backtestLoading$ = this._backtestLoadingSubject$.asObservable();
  readonly backtestError$ = this._backtestErrorSubject$.asObservable();

  loadForecast(productId: number): void {
    this._loadingSubject$.next(true);
    this._errorSubject$.next(null);
    this._insufficientSubject$.next(false);

    this._http.get<ForecastOutput>(`${environment.apiBaseUrl}/api/forecast/${productId}`).subscribe({
      next: (forecast) => {
        this._forecastSubject$.next(forecast);
        this._loadingSubject$.next(false);
      },
      error: (err: ApiError) => {
        this._forecastSubject$.next(null);
        this._insufficientSubject$.next(err.status === 400 && err.message.includes('недостаточно исторических данных'));
        this._errorSubject$.next(err.message);
        this._loadingSubject$.next(false);
      },
    });
  }

  clearForecast(): void {
    this._forecastSubject$.next(null);
    this._errorSubject$.next(null);
    this._insufficientSubject$.next(false);
  }

  loadBacktest(tailLength = 3): void {
    this._backtestLoadingSubject$.next(true);
    this._backtestErrorSubject$.next(null);
    const params = new HttpParams().set('tailLength', tailLength);

    this._http.get<BacktestOutput>(`${environment.apiBaseUrl}/api/forecast/backtest`, { params }).subscribe({
      next: (backtest) => {
        this._backtestSubject$.next(backtest);
        this._backtestLoadingSubject$.next(false);
      },
      error: (err: ApiError) => {
        this._backtestErrorSubject$.next(err.message);
        this._backtestLoadingSubject$.next(false);
      },
    });
  }
}
