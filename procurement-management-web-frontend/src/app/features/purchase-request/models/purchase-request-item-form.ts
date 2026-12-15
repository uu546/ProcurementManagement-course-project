import { FormControl, FormGroup } from '@angular/forms';

/** Группа контролов позиции заявки. */
export type PurchaseRequestItemForm = FormGroup<{
  /** Id товара. */
  productId: FormControl<number | null>;

  /** Количество товара в заявке. */
  quantity: FormControl<number>;

  /** Цена единицы товара на момент создания заявки. */
  productUnitPrice: FormControl<number>;
}>;
