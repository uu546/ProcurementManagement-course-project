import { Component, input } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { PurchaseRequestItemOutput } from '../../models/purchase-request-item-output';

/** Таблица позиций заявки. */
@Component({
  imports: [CurrencyPipe],
  selector: 'app-purchase-request-items-table',
  styleUrl: './purchase-request-items-table.component.scss',
  templateUrl: './purchase-request-items-table.component.html',
})
export class PurchaseRequestItemsTableComponent {
  /** Позиции заявки. */
  readonly items = input.required<PurchaseRequestItemOutput[]>();
}
