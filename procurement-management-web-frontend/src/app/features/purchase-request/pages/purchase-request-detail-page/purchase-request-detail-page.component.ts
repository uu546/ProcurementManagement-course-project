import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { AuthService } from '../../../../core/auth/auth.service';
import { PurchaseRequestItemsTableComponent } from '../../components/purchase-request-items-table/purchase-request-items-table.component';
import { PurchaseStatusBadgeComponent } from '../../components/purchase-status-badge/purchase-status-badge.component';
import { PurchaseRequestService } from '../../services/purchase-request.service';

/** Страница просмотра заявки с позициями и решением менеджера. */
@Component({
  imports: [CurrencyPipe, DatePipe, RouterLink, PurchaseRequestItemsTableComponent, PurchaseStatusBadgeComponent],
  selector: 'app-purchase-request-detail-page',
  styleUrl: './purchase-request-detail-page.component.scss',
  templateUrl: './purchase-request-detail-page.component.html',
})
export class PurchaseRequestDetailPageComponent {
  /** Сервис заявок на закупку. */
  private readonly _purchaseRequestService = inject(PurchaseRequestService);

  /** Сервис аутентификации. */
  private readonly _auth = inject(AuthService);

  /** Активированный маршрут. */
  private readonly _route = inject(ActivatedRoute);

  /** Заявка как сигнал компонента. */
  protected readonly request = toSignal(this._purchaseRequestService.request$, { initialValue: null });

  /** Признак загрузки как сигнал компонента. */
  protected readonly loading = toSignal(this._purchaseRequestService.requestLoading$, { initialValue: false });

  /** Ошибка загрузки как сигнал компонента. */
  protected readonly error = toSignal(this._purchaseRequestService.requestError$, { initialValue: null });

  /** Сессия пользователя как сигнал компонента. */
  private readonly _session$ = toSignal(this._auth.session$, { initialValue: this._auth.getSession() });

  /** Признак автора заявки. */
  protected readonly isAuthor = computed(() => this._session$()?.userId === this.request()?.createdBy);

  /** Id заявки из маршрута. */
  protected readonly purchaseRequestId = signal(Number(this._route.snapshot.paramMap.get('purchaseRequestId')));

  constructor() {
    this._purchaseRequestService.clearRequest();
    this._purchaseRequestService.loadRequest(this.purchaseRequestId());
  }

  /** Обработчик перезагрузки заявки. */
  protected onReload(): void {
    this._purchaseRequestService.loadRequest(this.purchaseRequestId());
  }
}
