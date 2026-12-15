import { Component, computed, input } from '@angular/core';
import { CurrencyPipe, DatePipe } from '@angular/common';
import { RouterLink } from '@angular/router';
import { PurchaseRequestOutput } from '../../models/purchase-request-output';
import { PurchaseStatusBadgeComponent } from '../purchase-status-badge/purchase-status-badge.component';

/** Карточка заявки в списке отдела. */
@Component({
  imports: [CurrencyPipe, DatePipe, RouterLink, PurchaseStatusBadgeComponent],
  selector: 'app-purchase-request-card',
  styleUrl: './purchase-request-card.component.scss',
  templateUrl: './purchase-request-card.component.html',
})
export class PurchaseRequestCardComponent {
  /** Выходная модель заявки на закупку. */
  readonly request = input.required<PurchaseRequestOutput>();

  /** Количество позиций заявки. */
  protected readonly itemsCount = computed(() => this.request().items.length);
}
