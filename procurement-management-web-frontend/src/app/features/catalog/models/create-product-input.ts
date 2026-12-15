/** Входная модель создания товара. */
export interface CreateProductInput {
  /** Код товара (неизменяемый после создания). */
  code: string;

  /** Название товара. */
  name: string;

  /** Текущая цена товара. */
  price: number;

  /** Относительный URL изображения (например, /images/products/sofa.jpg). Null, если изображения нет. */
  imageUrl: string | null;
}
