/** Входная модель позиции заявки. */
export interface CreatePurchaseRequestItemInput {
  /** Id товара. */
  productId: number;

  /** Количество товара в заявке. */
  quantity: number;

  /** Цена единицы товара на момент создания заявки. */
  productUnitPrice: number;
}
