import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, catchError, tap, throwError } from 'rxjs';
import { environment } from '../../../../environments/environment.development';
import { ApiError, mapHttpError } from '../../../core/api/api-error';
import { CreateProductInput } from '../models/create-product-input';
import { ProductOutput } from '../models/product-output';
import { UpdateProductInput } from '../models/update-product-input';

/** Сервис каталога товаров: состояние на BehaviorSubject. */
@Injectable({ providedIn: 'root' })
export class ProductService {
  /** HTTP-клиент. */
  private readonly http = inject(HttpClient);

  /** Источник списка товаров. */
  private readonly productsSubject = new BehaviorSubject<ProductOutput[]>([]);

  /** Источник признака загрузки. */
  private readonly loadingSubject = new BehaviorSubject<boolean>(false);

  /** Источник текста ошибки загрузки. */
  private readonly errorSubject = new BehaviorSubject<string | null>(null);

  /** Поток списка товаров. */
  readonly products$ = this.productsSubject.asObservable();

  /** Поток признака загрузки. */
  readonly loading$ = this.loadingSubject.asObservable();

  /** Поток текста ошибки загрузки. */
  readonly error$ = this.errorSubject.asObservable();

  /** Метод получает список товаров. */
  loadProducts(): void {
    this.loadingSubject.next(true);
    this.errorSubject.next(null);

    this.http.get<ProductOutput[]>(`${environment.apiBaseUrl}/api/product`).subscribe({
      next: (products) => {
        this.productsSubject.next(products);
        this.loadingSubject.next(false);
      },
      error: (err: ApiError) => {
        this.errorSubject.next(err.message);
        this.loadingSubject.next(false);
      },
    });
  }

  /**
   * Метод создает товар.
   * @param input Входная модель создания товара.
   * @returns Поток результата операции.
   */
  createProduct(input: CreateProductInput): Observable<void> {
    return this.http.post<void>(`${environment.apiBaseUrl}/api/product`, input).pipe(
      tap(() => this.loadProducts()),
      catchError((e) => throwError(() => mapHttpError(e))),
    );
  }

  /**
   * Метод обновляет товар.
   * @param input Входная модель обновления товара.
   * @returns Поток результата операции.
   */
  updateProduct(input: UpdateProductInput): Observable<void> {
    return this.http.put<void>(`${environment.apiBaseUrl}/api/product`, input).pipe(
      tap(() => this.loadProducts()),
      catchError((e) => throwError(() => mapHttpError(e))),
    );
  }

  /**
   * Метод удаляет товар. При наличии связанных записей БД отклонит удаление (FK Restrict).
   * @param productId Id товара.
   * @returns Поток результата операции.
   */
  deleteProduct(productId: number): Observable<void> {
    return this.http.delete<void>(`${environment.apiBaseUrl}/api/product/${productId}`).pipe(
      tap(() => this.loadProducts()),
      catchError((e) => throwError(() => mapHttpError(e))),
    );
  }
}
