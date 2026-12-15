import { CreatePurchaseRequestItemInput } from './create-purchase-request-item-input';

/** Входная модель создания заявки. */
export interface CreatePurchaseRequestInput {
  /** Позиции заявки. */
  items: CreatePurchaseRequestItemInput[];
}
