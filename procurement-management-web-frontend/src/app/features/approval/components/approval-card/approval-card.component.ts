import { Component, computed, input, output, signal } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { PurchaseRequestOutput } from '../../../purchase-request/models/purchase-request-output';
import { PurchaseRequestItemsTableComponent } from '../../../purchase-request/components/purchase-request-items-table/purchase-request-items-table.component';
import { PurchaseStatusBadgeComponent } from '../../../purchase-request/components/purchase-status-badge/purchase-status-badge.component';

/** Карточка заявки с деталями и действиями менеджера. */
@Component({
  imports: [CurrencyPipe, DatePipe, RouterLink, PurchaseRequestItemsTableComponent, PurchaseStatusBadgeComponent],
  selector: 'app-approval-card',
  styleUrl: './approval-card.component.scss',
  templateUrl: './approval-card.component.html',
})
export class ApprovalCardComponent {
  /** Данные отображаемой заявки. */
  readonly request = input.required<PurchaseRequestOutput>();

  /** Признак отправки решения для этой заявки. */
  readonly deciding = input(false);

  /** Признак отправки решения по любой заявке в очереди. */
  readonly decisionInProgress = input(false);

  /** Признак доступности действий согласования. */
  readonly canDecide = input(false);

  /** Событие согласования заявки. */
  readonly approve = output<PurchaseRequestOutput>();

  /** Событие начала отклонения заявки. */
  readonly reject = output<PurchaseRequestOutput>();

  /** Признак раскрытого списка позиций заявки. */
  protected readonly expanded = signal(false);

  /** Количество позиций в заявке. */
  protected readonly itemsCount = computed(() => this.request().items.length);

  /** Метод переключает отображение позиций заявки. */
  protected onToggleItems(): void {
    this.expanded.update((value) => !value);
  }

  /** Метод передаёт событие согласования родительской странице. */
  protected onApprove(): void {
    this.approve.emit(this.request());
  }

  /** Метод передаёт событие отклонения родительской странице. */
  protected onReject(): void {
    this.reject.emit(this.request());
  }
}
