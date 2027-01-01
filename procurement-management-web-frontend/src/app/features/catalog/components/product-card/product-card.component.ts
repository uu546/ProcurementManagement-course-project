import { Component, computed, effect, input, output, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { environment } from '../../../../../environments/environment.development';
import { ProductOutput } from '../../models/product-output';

/** Карточка товара: изображение, код, название, цена и действия менеджера. */
@Component({
  imports: [CurrencyPipe],
  selector: 'app-product-card',
  styleUrl: './product-card.component.scss',
  templateUrl: './product-card.component.html',
})
export class ProductCardComponent {
  /** Выходная модель товара. */
  readonly product = input.required<ProductOutput>();

  /** Признак доступности действий менеджера. */
  readonly canManage = input(false);

  /** Событие запроса редактирования товара. */
  readonly edit = output<ProductOutput>();

  /** Событие запроса удаления товара. */
  readonly remove = output<ProductOutput>();

  /** Признак ошибки загрузки изображения. */
  private readonly _imageFailed = signal(false);

  /** URL изображения товара или заглушки. */
  protected readonly imageSrc = computed(() => {
    const imageUrl = this.product().imageUrl;

    return !imageUrl || this._imageFailed()
      ? `${environment.apiBaseUrl}/images/default-image.png`
      : `${environment.apiBaseUrl}${imageUrl}`;
  });

  constructor() {
    effect(() => {
      this.product();
      this._imageFailed.set(false);
    });
  }

  /** Обработчик ошибки загрузки изображения. */
  protected onImageError(): void {
    this._imageFailed.set(true);
  }

  /** Обработчик запроса редактирования. */
  protected onEdit(): void {
    this.edit.emit(this.product());
  }

  /** Обработчик запроса удаления. */
  protected onRemove(): void {
    this.remove.emit(this.product());
  }
}
