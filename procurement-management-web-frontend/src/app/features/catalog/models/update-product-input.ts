/** Входная модель обновления товара. */
export interface UpdateProductInput {
  /** Id товара. */
  productId: number;

  /** Название товара. */
  name: string;

  /** Текущая цена товара. */
  price: number;

  /** Относительный URL изображения. Null, если изображения нет. */
  imageUrl: string | null;
}
