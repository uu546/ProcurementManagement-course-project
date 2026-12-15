/** Выходная модель позиции заявки. */
export interface PurchaseRequestItemOutput {
  /** Id позиции. */
  id: number;

  /** Id товара. */
  productId: number;

  /** Код товара. */
  productCode: string;

  /** Название товара. */
  productName: string;

  /** Количество товара в заявке. */
  quantity: number;

  /** Цена единицы товара на момент создания заявки (снапшот). */
  productUnitPrice: number;

  /** Стоимость позиции. */
  totalPrice: number;
}
