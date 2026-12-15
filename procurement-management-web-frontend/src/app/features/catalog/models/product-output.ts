/** Выходная модель товара. */
export interface ProductOutput {
  /** Id товара. */
  id: number;

  /** Код товара. */
  code: string;

  /** Название товара. */
  name: string;

  /** Текущая цена товара. */
  price: number;

  /** Относительный URL изображения. */
  imageUrl: string | null;
}
