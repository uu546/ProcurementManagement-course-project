import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, catchError, tap, throwError } from 'rxjs';
import { environment } from '../../../../environments/environment.development';
import { ApiError, mapHttpError } from '../../../core/api/api-error';
import { CreateDepartmentInput } from '../models/create-department-input';
import { DepartmentOutput } from '../models/department-output';
import { UpdateDepartmentInput } from '../models/update-department-input';

/** Сервис справочника подразделений: состояние на BehaviorSubject. */
@Injectable({ providedIn: 'root' })
export class DepartmentService {
  /** HTTP-клиент. */
  private readonly _http = inject(HttpClient);

  /** Источник списка подразделений. */
  private readonly _departmentsSubject$ = new BehaviorSubject<DepartmentOutput[]>([]);

  /** Источник признака загрузки. */
  private readonly _loadingSubject$ = new BehaviorSubject<boolean>(false);

  /** Источник текста ошибки загрузки. */
  private readonly _errorSubject$ = new BehaviorSubject<string | null>(null);

  /** Поток списка подразделений. */
  readonly departments$ = this._departmentsSubject$.asObservable();

  /** Поток признака загрузки. */
  readonly loading$ = this._loadingSubject$.asObservable();

  /** Поток текста ошибки загрузки. */
  readonly error$ = this._errorSubject$.asObservable();

  /** Метод получает список подразделений. */
  loadDepartments(): void {
    this._loadingSubject$.next(true);
    this._errorSubject$.next(null);

    this._http.get<DepartmentOutput[]>(`${environment.apiBaseUrl}/api/department`).subscribe({
      next: (departments) => {
        this._departmentsSubject$.next(departments);
        this._loadingSubject$.next(false);
      },
      error: (err: ApiError) => {
        this._errorSubject$.next(err.message);
        this._loadingSubject$.next(false);
      },
    });
  }

  /**
   * Метод создает подразделение.
   * @param input Входная модель создания подразделения.
   * @returns Поток результата операции.
   */
  createDepartment(input: CreateDepartmentInput): Observable<void> {
    return this._http.post<void>(`${environment.apiBaseUrl}/api/department`, input).pipe(
      tap(() => this.loadDepartments()),
      catchError((e) => throwError(() => mapHttpError(e))),
    );
  }

  /**
   * Метод обновляет подразделение.
   * @param input Входная модель обновления подразделения.
   * @returns Поток результата операции.
   */
  updateDepartment(input: UpdateDepartmentInput): Observable<void> {
    return this._http.put<void>(`${environment.apiBaseUrl}/api/department`, input).pipe(
      tap(() => this.loadDepartments()),
      catchError((e) => throwError(() => mapHttpError(e))),
    );
  }

  /**
   * Метод удаляет подразделение. При наличии связанных записей БД отклонит удаление (FK Restrict).
   * @param departmentId Id подразделения.
   * @returns Поток результата операции.
   */
  deleteDepartment(departmentId: number): Observable<void> {
    return this._http.delete<void>(`${environment.apiBaseUrl}/api/department/${departmentId}`).pipe(
      tap(() => this.loadDepartments()),
      catchError((e) => throwError(() => mapHttpError(e))),
    );
  }
}
