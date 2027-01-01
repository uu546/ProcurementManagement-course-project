import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ApiError } from '../../../../core/api/api-error';
import { AuthService } from '../../../../core/auth/auth.service';
import { ProductCardComponent } from '../../components/product-card/product-card.component';
import { ProductFormComponent } from '../../components/product-form/product-form.component';
import { ProductFormValue } from '../../models/product-form-value';
import { ProductOutput } from '../../models/product-output';
import { ProductService } from '../../services/product.service';

/** Страница каталога товаров: список, поиск и CRUD менеджера. */
@Component({
  imports: [ProductCardComponent, ProductFormComponent],
  selector: 'app-product-list-page',
  styleUrl: './product-list-page.component.scss',
  templateUrl: './product-list-page.component.html',
})
export class ProductListPageComponent {
  /** Сервис каталога товаров. */
  private readonly _productService = inject(ProductService);

  /** Сервис аутентификации. */
  private readonly _auth = inject(AuthService);

  /** Список товаров как сигнал компонента. */
  protected readonly products = toSignal(this._productService.products$, { initialValue: [] });

  /** Признак загрузки как сигнал компонента. */
  protected readonly loading = toSignal(this._productService.loading$, { initialValue: false });

  /** Ошибка загрузки как сигнал компонента. */
  protected readonly error = toSignal(this._productService.error$, { initialValue: null });

  /** Сессия пользователя как сигнал компонента. */
  private readonly _session$ = toSignal(this._auth.session$, { initialValue: this._auth.getSession() });

  /** Признак роли менеджера. */
  protected readonly canManage = computed(() => this._session$()?.roles.includes('DepartmentManager') ?? false);

  /** Строка поиска. */
  protected readonly search = signal('');

  /** Признак открытой формы. */
  protected readonly formOpen = signal(false);

  /** Редактируемый товар или null. */
  protected readonly editing = signal<ProductOutput | null>(null);

  /** Признак выполнения мутации. */
  protected readonly saving = signal(false);

  /** Текст ошибки мутации или null. */
  protected readonly formError = signal<string | null>(null);

  /** Текст ошибки операции со списком или null. */
  protected readonly actionError = signal<string | null>(null);

  /** Отфильтрованный список товаров. */
  protected readonly filtered = computed(() => {
    const query = this.search().trim().toLowerCase();
    const products = this.products();

    return query
      ? products.filter((p) => p.name.toLowerCase().includes(query) || p.code.toLowerCase().includes(query))
      : products;
  });

  constructor() {
    this._productService.loadProducts();
  }

  /**
   * Обработчик ввода строки поиска.
   * @param event Событие ввода.
   */
  protected onSearch(event: Event): void {
    this.search.set((event.target as HTMLInputElement).value);
  }

  /** Обработчик открытия формы создания. */
  protected onOpenCreate(): void {
    this.editing.set(null);
    this.formError.set(null);
    this.actionError.set(null);
    this.formOpen.set(true);
  }

  /**
   * Обработчик открытия формы редактирования.
   * @param product Выходная модель товара.
   */
  protected onOpenEdit(product: ProductOutput): void {
    this.editing.set(product);
    this.formError.set(null);
    this.actionError.set(null);
    this.formOpen.set(true);
  }

  /** Обработчик закрытия формы. */
  protected onCloseForm(): void {
    this.formOpen.set(false);
    this.editing.set(null);
    this.formError.set(null);
  }

  /**
   * Обработчик отправки формы товара.
   * @param value Значения формы товара.
   */
  protected onSubmit(value: ProductFormValue): void {
    const editing = this.editing();
    this.saving.set(true);
    this.formError.set(null);

    const request$ = editing
      ? this._productService.updateProduct({
          productId: editing.id,
          name: value.name,
          price: value.price,
          imageUrl: value.imageUrl,
        })
      : this._productService.createProduct(value);

    request$.subscribe({
      next: () => {
        this.saving.set(false);
        this.onCloseForm();
      },
      error: (err: ApiError) => {
        this.formError.set(err.message);
        this.saving.set(false);
      },
    });
  }

  /**
   * Обработчик удаления товара.
   * @param product Выходная модель товара.
   */
  protected onDelete(product: ProductOutput): void {
    if (!confirm(`Удалить товар «${product.name}»?`)) {
      return;
    }

    this.actionError.set(null);

    this._productService.deleteProduct(product.id).subscribe({
      error: (err: ApiError) => this.actionError.set(err.message),
    });
  }
}
