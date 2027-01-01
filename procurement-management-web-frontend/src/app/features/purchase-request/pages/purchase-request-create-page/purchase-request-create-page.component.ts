import { Component, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { Router, RouterLink } from '@angular/router';
import { ApiError } from '../../../../core/api/api-error';
import { ProductService } from '../../../catalog/services/product.service';
import { PurchaseRequestFormComponent } from '../../components/purchase-request-form/purchase-request-form.component';
import { CreatePurchaseRequestInput } from '../../models/create-purchase-request-input';
import { PurchaseRequestService } from '../../services/purchase-request.service';

/** Страница создания заявки сотрудником. */
@Component({
  imports: [RouterLink, PurchaseRequestFormComponent],
  selector: 'app-purchase-request-create-page',
  styleUrl: './purchase-request-create-page.component.scss',
  templateUrl: './purchase-request-create-page.component.html',
})
export class PurchaseRequestCreatePageComponent {
  /** Сервис заявок на закупку. */
  private readonly _purchaseRequestService = inject(PurchaseRequestService);

  /** Сервис каталога товаров. */
  private readonly _productService = inject(ProductService);

  /** Роутер приложения. */
  private readonly _router = inject(Router);

  /** Список товаров каталога как сигнал компонента. */
  protected readonly products = toSignal(this._productService.products$, { initialValue: [] });

  /** Ошибка загрузки каталога как сигнал компонента. */
  protected readonly catalogError = toSignal(this._productService.error$, { initialValue: null });

  /** Признак выполнения запроса. */
  protected readonly saving = signal(false);

  /** Текст ошибки создания или null. */
  protected readonly error = signal<string | null>(null);

  /** Признак расхождения цен с каталогом. */
  protected readonly priceConflict = signal(false);

  constructor() {
    this._productService.loadProducts();
  }

  /**
   * Обработчик отправки формы заявки.
   * @param input Входная модель создания заявки.
   */
  protected onSubmit(input: CreatePurchaseRequestInput): void {
    this.saving.set(true);
    this.error.set(null);
    this.priceConflict.set(false);

    this._purchaseRequestService.createRequest(input).subscribe({
      next: () =>  this._router.navigate(['/purchase-request']),
      error: (err: ApiError) => {
        this.error.set(err.message);
        this.priceConflict.set(err.status === 400 && err.message.includes('Цена товара изменилась'));
        this.saving.set(false);
      },
    });
  }

  /** Обработчик обновления цен из каталога. */
  protected onReloadPrices(): void {
    this.error.set(null);
    this.priceConflict.set(false);
    this._productService.loadProducts();
  }

  /** Обработчик отмены создания. */
  protected onCancel(): void {
     this._router.navigate(['/purchase-request']);
  }
}
