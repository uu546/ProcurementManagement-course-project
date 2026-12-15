import { Component, computed, input } from '@angular/core';
import { PURCHASE_REQUEST_STATUS_LABELS, PurchaseRequestStatus } from '../../models/purchase-request-status';

/** Бейдж статуса согласования заявки. */
@Component({
  imports: [],
  selector: 'app-purchase-status-badge',
  styleUrl: './purchase-status-badge.component.scss',
  templateUrl: './purchase-status-badge.component.html',
})
export class PurchaseStatusBadgeComponent {
  /** Статус согласования заявки. */
  readonly status = input.required<PurchaseRequestStatus>();

  /** Отображаемое название статуса. */
  protected readonly label = computed(() => PURCHASE_REQUEST_STATUS_LABELS[this.status()]);

  /** БЭМ-модификатор бейджа по статусу. */
  protected readonly modifier = computed(() => {
    const status = this.status();
    return status === 'Approved' ? 'badge--approved' : status === 'Rejected' ? 'badge--rejected' : 'badge--pending';
  });
}
