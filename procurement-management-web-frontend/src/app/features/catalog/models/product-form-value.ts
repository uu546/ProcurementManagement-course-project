/** Значения формы товара. */
export interface ProductFormValue {
  /** Код товара (неизменяемый после создания). */
  code: string;

  /** Название товара. */
  name: string;

  /** Текущая цена товара. */
  price: number;

  /** Относительный URL изображения. Null, если изображения нет. */
  imageUrl: string | null;
}
