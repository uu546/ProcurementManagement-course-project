import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ApiError } from '../../../../core/api/api-error';
import { PurchaseRequestOutput } from '../../../purchase-request/models/purchase-request-output';
import { PurchaseRequestStatus } from '../../../purchase-request/models/purchase-request-status';
import { PurchaseRequestService } from '../../../purchase-request/services/purchase-request.service';
import { ApprovalCardComponent } from '../../components/approval-card/approval-card.component';
import { RejectFormComponent } from '../../components/reject-form/reject-form.component';
import { RejectFormValue } from '../../models/reject-form-value';
import { ApprovalService } from '../../services/approval.service';

/** Страница очереди заявок для решений менеджера. */
@Component({
  imports: [ApprovalCardComponent, RejectFormComponent],
  selector: 'app-approval-page',
  styleUrl: './approval-page.component.scss',
  templateUrl: './approval-page.component.html',
})
export class ApprovalPageComponent {
  /** Сервис отправки решений по заявкам. */
  private readonly _approvalService = inject(ApprovalService);

  /** Сервис загрузки списка заявок. */
  private readonly _purchaseRequestService = inject(PurchaseRequestService);

  /** Список заявок текущего отдела. */
  protected readonly requests = toSignal(this._purchaseRequestService.requests$, { initialValue: [] });

  /** Признак загрузки списка заявок. */
  protected readonly loading = toSignal(this._purchaseRequestService.loading$, { initialValue: false });

  /** Ошибка загрузки списка заявок. */
  protected readonly listError = toSignal(this._purchaseRequestService.error$, { initialValue: null });

  /** Id заявки, для которой отправляется решение. */
  protected readonly decidingId = toSignal(this._approvalService.deciding$, { initialValue: null });

  /** Признак отправки решения по любой заявке. */
  protected readonly decisionInProgress = computed(() => this.decidingId() !== null);

  /** Ошибка отправки решения. */
  protected readonly decisionError = toSignal(this._approvalService.error$, { initialValue: null });

  /** Уведомление об успешном решении. */
  protected readonly notice = toSignal(this._approvalService.notice$, { initialValue: null });

  /** Выбранный статус для фильтрации очереди. */
  protected readonly status = signal<PurchaseRequestStatus>('PendingApproval');

  /** Id заявки, для которой раскрыта форма отказа. */
  protected readonly rejectingId = signal<number | null>(null);

  /** Текст поискового запроса. */
  protected readonly search = signal('');

  /** Признак отображения очереди заявок, ожидающих решения. */
  protected readonly isQueue = computed(() => this.status() === 'PendingApproval');

  /** Заявки, отфильтрованные по номеру или имени создателя. */
  protected readonly filtered = computed(() => {
    const query = this.search().trim().toLowerCase();
    const requests = this.requests();
    return query
      ? requests.filter(
          (request) => String(request.id).includes(query) || request.creatorFullName.toLowerCase().includes(query),
        )
      : requests;
  });

  constructor() {
    this._approvalService.clearFeedback();
    // При открытии страницы показываем заявки, ожидающие решения менеджера.
    this._purchaseRequestService.loadRequests('PendingApproval');
  }

  /**
   * Метод переключает статусный фильтр и загружает соответствующий список.
   * @param status Выбранный статус заявки.
   */
  protected onTab(status: PurchaseRequestStatus): void {
    this.status.set(status);
    this.rejectingId.set(null);
    this._approvalService.clearFeedback();
    this._purchaseRequestService.loadRequests(status);
  }

  /**
   * Метод обновляет поисковую строку.
   * @param event Событие ввода в поле поиска.
   */
  protected onSearch(event: Event): void {
    this.search.set((event.target as HTMLInputElement).value);
  }

  /** Метод повторно загружает заявки с текущим статусным фильтром. */
  protected onReload(): void {
    this._purchaseRequestService.loadRequests(this.status());
  }

  /**
   * Метод начинает согласование заявки.
   * @param request Заявка для согласования.
   */
  protected onApprove(request: PurchaseRequestOutput): void {
    if (this.decisionInProgress()) return;

    this.rejectingId.set(null);
    this._approvalService.approvePurchaseRequest(request.id).subscribe({
      next: () => this._purchaseRequestService.loadRequests(this.status()),
      error: (err: ApiError) => this.reloadOnConflict(err),
    });
  }

  /**
   * Метод открывает форму отклонения выбранной заявки.
   * @param request Заявка для отклонения.
   */
  protected onRejectStart(request: PurchaseRequestOutput): void {
    if (this.decisionInProgress()) return;

    this._approvalService.clearFeedback();
    this.rejectingId.set(request.id);
  }

  /** Метод закрывает форму отклонения без отправки решения. */
  protected onRejectCancel(): void {
    this.rejectingId.set(null);
    this._approvalService.clearFeedback();
  }

  /**
   * Метод отправляет отказ с введённым комментарием.
   * @param value Значения формы отказа.
   */
  protected onRejectSubmit(value: RejectFormValue): void {
    if (this.decisionInProgress()) return;

    const purchaseRequestId = this.rejectingId();
    if (purchaseRequestId === null) return;

    this._approvalService.rejectPurchaseRequest(purchaseRequestId, { comment: value.comment }).subscribe({
      next: () => {
        this.rejectingId.set(null);
        this._purchaseRequestService.loadRequests(this.status());
      },
      error: (err: ApiError) => this.reloadOnConflict(err),
    });
  }

  /**
   * Метод обновляет список, если заявку уже рассмотрели параллельно.
   * @param err Ошибка API при отправке решения.
   */
  private reloadOnConflict(err: ApiError): void {
    if (err.status === 409 || err.message.includes('уже рассмотрена')) {
      this.rejectingId.set(null);
      this._purchaseRequestService.loadRequests(this.status());
    }
  }
}
