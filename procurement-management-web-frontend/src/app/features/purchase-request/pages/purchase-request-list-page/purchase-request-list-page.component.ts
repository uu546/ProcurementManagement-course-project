import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../../core/auth/auth.service';
import { PurchaseRequestCardComponent } from '../../components/purchase-request-card/purchase-request-card.component';
import { PurchaseRequestStatus } from '../../models/purchase-request-status';
import { PurchaseRequestService } from '../../services/purchase-request.service';

/** Страница списка заявок своего отдела. */
@Component({
  imports: [RouterLink, PurchaseRequestCardComponent],
  selector: 'app-purchase-request-list-page',
  styleUrl: './purchase-request-list-page.component.scss',
  templateUrl: './purchase-request-list-page.component.html',
})
export class PurchaseRequestListPageComponent {
  /** Сервис заявок на закупку. */
  private readonly _purchaseRequestService = inject(PurchaseRequestService);

  /** Сервис аутентификации. */
  private readonly _auth = inject(AuthService);

  /** Список заявок как сигнал компонента. */
  protected readonly requests = toSignal(this._purchaseRequestService.requests$, { initialValue: [] });

  /** Признак загрузки как сигнал компонента. */
  protected readonly loading = toSignal(this._purchaseRequestService.loading$, { initialValue: false });

  /** Ошибка загрузки как сигнал компонента. */
  protected readonly error = toSignal(this._purchaseRequestService.error$, { initialValue: null });

  /** Сессия пользователя как сигнал компонента. */
  private readonly _session$ = toSignal(this._auth.session$, { initialValue: this._auth.getSession() });

  /** Признак роли сотрудника: создание заявок доступно только сотрудникам. */
  protected readonly canCreate = computed(() => this._session$()?.roles.includes('Employee') ?? false);

  /** Активный фильтр по статусу. */
  protected readonly status = signal<PurchaseRequestStatus | null>(null);

  /** Строка поиска по номеру и создателю. */
  protected readonly search = signal('');

  /** Отфильтрованный список заявок. */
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
    this._purchaseRequestService.loadRequests();
  }

  /**
   * Обработчик смены фильтра по статусу.
   * @param status Статус согласования или null.
   */
  protected onFilter(status: PurchaseRequestStatus | null): void {
    this.status.set(status);
    this._purchaseRequestService.loadRequests(status);
  }

  /**
   * Обработчик ввода строки поиска.
   * @param event Событие ввода.
   */
  protected onSearch(event: Event): void {
    this.search.set((event.target as HTMLInputElement).value);
  }

  /** Обработчик перезагрузки списка. */
  protected onReload(): void {
    this._purchaseRequestService.loadRequests(this.status());
  }
}
