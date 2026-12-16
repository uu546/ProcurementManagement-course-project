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
  private readonly http = inject(HttpClient);

  /** Источник списка заявок отдела. */
  private readonly requestsSubject = new BehaviorSubject<PurchaseRequestOutput[]>([]);

  /** Источник признака загрузки списка. */
  private readonly loadingSubject = new BehaviorSubject<boolean>(false);

  /** Источник текста ошибки загрузки списка. */
  private readonly errorSubject = new BehaviorSubject<string | null>(null);

  /** Номер последнего запроса списка для игнорирования устаревших ответов. */
  private requestsLoadId = 0;

  /** Источник текущей заявки. */
  private readonly requestSubject = new BehaviorSubject<PurchaseRequestOutput | null>(null);

  /** Источник признака загрузки заявки. */
  private readonly requestLoadingSubject = new BehaviorSubject<boolean>(false);

  /** Источник текста ошибки загрузки заявки. */
  private readonly requestErrorSubject = new BehaviorSubject<string | null>(null);

  /** Поток списка заявок отдела. */
  readonly requests$ = this.requestsSubject.asObservable();

  /** Поток признака загрузки списка. */
  readonly loading$ = this.loadingSubject.asObservable();

  /** Поток текста ошибки загрузки списка. */
  readonly error$ = this.errorSubject.asObservable();

  /** Поток текущей заявки. */
  readonly request$ = this.requestSubject.asObservable();

  /** Поток признака загрузки заявки. */
  readonly requestLoading$ = this.requestLoadingSubject.asObservable();

  /** Поток текста ошибки загрузки заявки. */
  readonly requestError$ = this.requestErrorSubject.asObservable();

  /**
   * Метод получает заявки своего отдела с опциональным фильтром по статусу.
   * @param status Статус согласования или null.
   */
  loadRequests(status: PurchaseRequestStatus | null = null): void {
    const loadId = ++this.requestsLoadId;
    this.loadingSubject.next(true);
    this.errorSubject.next(null);

    const params = status ? new HttpParams().set('status', status) : new HttpParams();

    this.http.get<PurchaseRequestOutput[]>(`${environment.apiBaseUrl}/api/purchase-request`, { params }).subscribe({
      next: (requests) => {
        if (loadId !== this.requestsLoadId) return;

        this.requestsSubject.next(requests);
        this.loadingSubject.next(false);
      },
      error: (err: unknown) => {
        if (loadId !== this.requestsLoadId) return;

        this.errorSubject.next(mapHttpError(err).message);
        this.requestsSubject.next([]);
        this.loadingSubject.next(false);
      },
    });
  }

  /**
   * Метод получает заявку по Id.
   * @param purchaseRequestId Id заявки.
   */
  loadRequest(purchaseRequestId: number): void {
    this.requestLoadingSubject.next(true);
    this.requestErrorSubject.next(null);

    this.http
      .get<PurchaseRequestOutput>(`${environment.apiBaseUrl}/api/purchase-request/${purchaseRequestId}`)
      .subscribe({
        next: (request) => {
          this.requestSubject.next(request);
          this.requestLoadingSubject.next(false);
        },
        error: (err: unknown) => {
          this.requestErrorSubject.next(mapHttpError(err).message);
          this.requestSubject.next(null);
          this.requestLoadingSubject.next(false);
        },
      });
  }

  /** Метод очищает текущую заявку. */
  clearRequest(): void {
    this.requestSubject.next(null);
    this.requestErrorSubject.next(null);
  }

  /**
   * Метод создает заявку.
   * @param input Входная модель создания заявки.
   * @returns Поток результата операции.
   */
  createRequest(input: CreatePurchaseRequestInput): Observable<void> {
    return this.http.post<void>(`${environment.apiBaseUrl}/api/purchase-request`, input).pipe(
      tap(() => this.loadRequests()),
      catchError((e) => throwError(() => mapHttpError(e))),
    );
  }
}
