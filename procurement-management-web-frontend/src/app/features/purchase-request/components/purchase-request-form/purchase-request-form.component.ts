import { Component, computed, effect, input, output } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { CurrencyPipe } from '@angular/common';
import {
  AbstractControl,
  FormArray,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  ValidationErrors,
  Validators,
} from '@angular/forms';
import { ProductOutput } from '../../../catalog/models/product-output';
import { CreatePurchaseRequestInput } from '../../models/create-purchase-request-input';
import { PurchaseRequestItemForm } from '../../models/purchase-request-item-form';

/**
 * Валидатор запрета дублей товара в заявке.
 * @param control Группа контролов формы заявки.
 * @returns Ошибка duplicateProducts или null.
 */
function uniqueProductsValidator(control: AbstractControl): ValidationErrors | null {
  const items = (control as FormGroup<{ items: FormArray<PurchaseRequestItemForm> }>).controls.items.controls;
  const ids = items.map((item) => item.controls.productId.value).filter((id): id is number => id !== null);

  return new Set(ids).size === ids.length ? null : { duplicateProducts: true };
}
function maxTotalAmountValidator(control: AbstractControl): ValidationErrors | null {
  const form = control as FormGroup;
  const items = form.get('items') as FormArray | null;

  if (!items) return null;

  const sum = items.controls.reduce(
    (acc, item) => acc + (item.get('quantity')?.value ?? 0) * (item.get('productUnitPrice')?.value ?? 0),
    0,
  );

  const maxAmount = 100_000_000;

  return sum > maxAmount ? { maxTotalAmount: { max: maxAmount, actual: sum } } : null;
}

/** Форма создания заявки: позиции, количество и снапшот цены из каталога. */
@Component({
  imports: [ReactiveFormsModule, CurrencyPipe],
  selector: 'app-purchase-request-form',
  styleUrl: './purchase-request-form.component.scss',
  templateUrl: './purchase-request-form.component.html',
})
export class PurchaseRequestFormComponent {
  /** Список товаров каталога с актуальными ценами. */
  readonly products = input.required<ProductOutput[]>();

  /** Признак выполнения запроса. */
  readonly loading = input(false);

  /** Текст ошибки сервера или null. */
  readonly error = input<string | null>(null);

  /** Событие отправки валидных значений формы. */
  readonly submitted = output<CreatePurchaseRequestInput>();

  /** Событие отмены создания. */
  readonly cancelled = output<void>();

  /** Массив контролов позиций заявки. */
  readonly items = new FormArray<PurchaseRequestItemForm>([]);

  /** Группа контролов формы заявки. */
  readonly form = new FormGroup(
    { items: this.items },
    { validators: [uniqueProductsValidator, maxTotalAmountValidator] },
  );

  /** Снимок значений формы для пересчёта итога. */
  private readonly _formValue$ = toSignal(this.form.valueChanges, { initialValue: null });

  /** Итоговая сумма заявки по текущим значениям формы. */
  protected readonly totalAmount = computed(() => {
    this._formValue$();

    const sum = this.items.controls.reduce(
      (sum, item) => sum + item.controls.quantity.value * item.controls.productUnitPrice.value,
      0,
    );

    return sum;
  });

  constructor() {
    this.onAddItem();

    effect(() => {
      const products = this.products();

      for (const item of this.items.controls) {
        const productId = item.controls.productId.value;
        const product = products.find((p) => p.id === productId);

        if (product) {
          item.controls.productUnitPrice.setValue(product.price);
        }
      }
    });
  }

  /**
   * Метод получает товары, доступные для выбора в строке.
   * @param index Индекс позиции.
   * @returns Список товаров без уже выбранных в других позициях.
   */
  protected availableProducts(index: number): ProductOutput[] {
    const selected = this.items.controls
      .filter((_, i) => i !== index)
      .map((item) => item.controls.productId.value)
      .filter((id): id is number => id !== null);

    return this.products().filter((product) => !selected.includes(product.id));
  }

  /** Обработчик добавления позиции. */
  protected onAddItem(): void {
    this.items.push(
      new FormGroup({
        productId: new FormControl<number | null>(null, { validators: [Validators.required] }),
        quantity: new FormControl(1, {
          nonNullable: true,
          validators: [Validators.required, Validators.min(1), Validators.max(100)],
        }),
        productUnitPrice: new FormControl(0, {
          nonNullable: true,
          validators: [Validators.required, Validators.min(0.01)],
        }),
      }),
    );
  }

  /**
   * Обработчик удаления позиции.
   * @param index Индекс позиции.
   */
  protected onRemoveItem(index: number): void {
    this.items.removeAt(index);
  }

  /**
   * Обработчик выбора товара: фиксирует цену каталога в снапшот.
   * @param index Индекс позиции.
   */
  protected onProductChange(index: number): void {
    const item = this.items.at(index);
    const product = this.products().find((p) => p.id === item.controls.productId.value);

    item.controls.productUnitPrice.setValue(product?.price ?? 0);
  }

  /** Обработчик отправки формы. */
  protected onSubmit(): void {
    if (this.form.invalid || this.items.length === 0) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitted.emit({
      items: this.items.controls.map((item) => ({
        productId: item.controls.productId.value as number,
        quantity: item.controls.quantity.value,
        productUnitPrice: item.controls.productUnitPrice.value,
      })),
    });
  }

  /** Обработчик отмены создания. */
  protected onCancel(): void {
    this.cancelled.emit();
  }
}
