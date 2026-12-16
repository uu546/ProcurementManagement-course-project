import { Component, computed, effect, input, output } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ProductFormValue } from '../../models/product-form-value';
import { ProductOutput } from '../../models/product-output';

/** Форма товара: создание и редактирование. */
@Component({
  imports: [ReactiveFormsModule],
  selector: 'app-product-form',
  styleUrl: './product-form.component.scss',
  templateUrl: './product-form.component.html',
})
export class ProductFormComponent {
  /** Редактируемый товар или null при создании. */
  readonly product = input<ProductOutput | null>(null);

  /** Признак выполнения запроса. */
  readonly loading = input(false);

  /** Текст ошибки сервера или null. */
  readonly error = input<string | null>(null);

  /** Событие отправки валидных значений формы. */
  readonly submitted = output<ProductFormValue>();

  /** Событие закрытия формы. */
  readonly closed = output<void>();

  /** Признак режима редактирования. */
  protected readonly isEdit = computed(() => this.product() !== null);

  /** Группа контролов формы товара. */
  readonly form = new FormGroup({
    code: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.pattern(/^[A-Za-z0-9_-]{2,20}$/)],
    }),
    name: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(200)] }),
    price: new FormControl<number | null>(null, {
      validators: [Validators.required, Validators.min(0.01), Validators.max(10_000_000)],
    }),
    imageUrl: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(500)] }),
  });

  constructor() {
    effect(() => {
      const product = this.product();

      if (product) {
        this.form.patchValue({
          code: product.code,
          name: product.name,
          price: product.price,
          imageUrl: product.imageUrl ?? '',
        });
        this.form.controls.code.disable();
      } else {
        this.form.reset({ code: '', name: '', price: null, imageUrl: '' });
        this.form.controls.code.enable();
      }
    });
  }

  /** Обработчик отправки формы. */
  protected onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      console.log(this.form);
      return;
    }

    const value = this.form.getRawValue();

    this.submitted.emit({
      code: value.code.trim().toUpperCase(),
      name: value.name.trim(),
      price: value.price as number,
      imageUrl: value.imageUrl.trim() ? value.imageUrl.trim() : null,
    });
  }

  /** Обработчик закрытия формы. */
  protected onClose(): void {
    this.closed.emit();
  }
}
