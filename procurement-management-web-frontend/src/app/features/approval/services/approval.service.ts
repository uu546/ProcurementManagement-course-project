import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, catchError, finalize, tap, throwError } from 'rxjs';
import { environment } from '../../../../environments/environment.development';
import { mapHttpError } from '../../../core/api/api-error';
import { RejectPurchaseRequestInput } from '../models/reject-purchase-request-input';

/** Сервис согласования заявок: состояние решения на BehaviorSubject. */
@Injectable({ providedIn: 'root' })
export class ApprovalService {
  /** HTTP-клиент для отправки решений API. */
  private readonly http = inject(HttpClient);

  /** Id заявки, которая в данный момент обрабатывается. */
  private readonly decidingSubject = new BehaviorSubject<number | null>(null);

  /** Источник текста последней ошибки согласования. */
  private readonly errorSubject = new BehaviorSubject<string | null>(null);

  /** Источник уведомления о результате последнего решения. */
  private readonly noticeSubject = new BehaviorSubject<string | null>(null);

  /** Поток Id обрабатываемой заявки. */
  readonly deciding$ = this.decidingSubject.asObservable();

  /** Поток текста ошибки согласования. */
  readonly error$ = this.errorSubject.asObservable();

  /** Поток уведомления о результате согласования. */
  readonly notice$ = this.noticeSubject.asObservable();

  /**
   * Метод согласует заявку и публикует уведомление о результате.
   * @param purchaseRequestId Id заявки.
   * @returns Поток результата операции.
   */
  approvePurchaseRequest(purchaseRequestId: number): Observable<void> {
    this.decidingSubject.next(purchaseRequestId);
    this.errorSubject.next(null);
    this.noticeSubject.next(null);

    return this.http.post<void>(`${environment.apiBaseUrl}/api/approval/${purchaseRequestId}/approve`, {}).pipe(
      tap(() => this.noticeSubject.next(`Заявка №${purchaseRequestId} согласована.`)),
      finalize(() => this.decidingSubject.next(null)),
      catchError((e) => {
        const error = mapHttpError(e);
        this.errorSubject.next(error.message);
        return throwError(() => error);
      }),
    );
  }

  /**
   * Метод отклоняет заявку с комментарием менеджера.
   * @param purchaseRequestId Id заявки.
   * @param input Данные для отклонения заявки.
   * @returns Поток результата операции.
   */
  rejectPurchaseRequest(purchaseRequestId: number, input: RejectPurchaseRequestInput): Observable<void> {
    this.decidingSubject.next(purchaseRequestId);
    this.errorSubject.next(null);
    this.noticeSubject.next(null);

    return this.http.post<void>(`${environment.apiBaseUrl}/api/approval/${purchaseRequestId}/reject`, input).pipe(
      tap(() => this.noticeSubject.next(`Заявка №${purchaseRequestId} отклонена.`)),
      finalize(() => this.decidingSubject.next(null)),
      catchError((e) => {
        const error = mapHttpError(e);
        this.errorSubject.next(error.message);
        return throwError(() => error);
      }),
    );
  }

  /** Метод очищает ошибку и уведомление о результате решения. */
  clearFeedback(): void {
    this.errorSubject.next(null);
    this.noticeSubject.next(null);
  }
}
