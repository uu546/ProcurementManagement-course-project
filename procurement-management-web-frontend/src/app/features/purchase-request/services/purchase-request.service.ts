import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { BehaviorSubject, Observable, catchError, tap, throwError } from 'rxjs';
import { environment } from '../../../../environments/environment.development';
import { mapHttpError } from '../../../core/api/api-error';
import { CreatePurchaseRequestInput } from '../models/create-purchase-request-input';
import { PurchaseRequestOutput } from '../models/purchase-request-output';
import { PurchaseRequestStatus } from '../models/purchase-request-status';

/** Сервис заявок на закупку: состояние на BehaviorSubject. */
@Injectable({ providedIn: 'root' })
export class PurchaseRequestService {
  /** HTTP-клиент. */
  private readonly _http = inject(HttpClient);

  /** Источник списка заявок отдела. */
  private readonly _requestsSubject$ = new BehaviorSubject<PurchaseRequestOutput[]>([]);

  /** Источник признака загрузки списка. */
  private readonly _loadingSubject$ = new BehaviorSubject<boolean>(false);

  /** Источник текста ошибки загрузки списка. */
  private readonly _errorSubject$ = new BehaviorSubject<string | null>(null);

  /** Номер последнего запроса списка для игнорирования устаревших ответов. */
  private _requestsLoadId = 0;

  /** Источник текущей заявки. */
  private readonly _requestSubject$ = new BehaviorSubject<PurchaseRequestOutput | null>(null);

  /** Источник признака загрузки заявки. */
  private readonly _requestLoadingSubject$ = new BehaviorSubject<boolean>(false);

  /** Источник текста ошибки загрузки заявки. */
  private readonly _requestErrorSubject$ = new BehaviorSubject<string | null>(null);

  /** Поток списка заявок отдела. */
  readonly requests$ = this._requestsSubject$.asObservable();

  /** Поток признака загрузки списка. */
  readonly loading$ = this._loadingSubject$.asObservable();

  /** Поток текста ошибки загрузки списка. */
  readonly error$ = this._errorSubject$.asObservable();

  /** Поток текущей заявки. */
  readonly request$ = this._requestSubject$.asObservable();

  /** Поток признака загрузки заявки. */
  readonly requestLoading$ = this._requestLoadingSubject$.asObservable();

  /** Поток текста ошибки загрузки заявки. */
  readonly requestError$ = this._requestErrorSubject$.asObservable();

  /**
   * Метод получает заявки своего отдела с опциональным фильтром по статусу.
   * @param status Статус согласования или null.
   */
  loadRequests(status: PurchaseRequestStatus | null = null): void {
    const loadId = ++this._requestsLoadId;
    this._loadingSubject$.next(true);
    this._errorSubject$.next(null);

    const params = status ? new HttpParams().set('status', status) : new HttpParams();

    this._http.get<PurchaseRequestOutput[]>(`${environment.apiBaseUrl}/api/purchase-request`, { params }).subscribe({
      next: (requests) => {
        if (loadId !== this._requestsLoadId) return;

        this._requestsSubject$.next(requests);
        this._loadingSubject$.next(false);
      },
      error: (err: unknown) => {
        if (loadId !== this._requestsLoadId) return;

        this._errorSubject$.next(mapHttpError(err).message);
        this._requestsSubject$.next([]);
        this._loadingSubject$.next(false);
      },
    });
  }

  /**
   * Метод получает заявку по Id.
   * @param purchaseRequestId Id заявки.
   */
  loadRequest(purchaseRequestId: number): void {
    this._requestLoadingSubject$.next(true);
    this._requestErrorSubject$.next(null);

    this._http
      .get<PurchaseRequestOutput>(`${environment.apiBaseUrl}/api/purchase-request/${purchaseRequestId}`)
      .subscribe({
        next: (request) => {
          this._requestSubject$.next(request);
          this._requestLoadingSubject$.next(false);
        },
        error: (err: unknown) => {
          this._requestErrorSubject$.next(mapHttpError(err).message);
          this._requestSubject$.next(null);
          this._requestLoadingSubject$.next(false);
        },
      });
  }

  /** Метод очищает текущую заявку. */
  clearRequest(): void {
    this._requestSubject$.next(null);
    this._requestErrorSubject$.next(null);
  }

  /**
   * Метод создает заявку.
   * @param input Входная модель создания заявки.
   * @returns Поток результата операции.
   */
  createRequest(input: CreatePurchaseRequestInput): Observable<void> {
    return this._http.post<void>(`${environment.apiBaseUrl}/api/purchase-request`, input).pipe(
      tap(() => this.loadRequests()),
      catchError((e) => throwError(() => mapHttpError(e))),
    );
  }
}
