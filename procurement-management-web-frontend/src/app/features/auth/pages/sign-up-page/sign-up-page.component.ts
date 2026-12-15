import { HttpClient } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { environment } from '../../../../../environments/environment.development';
import { ApiError } from '../../../../core/api/api-error';
import { AuthService } from '../../../../core/auth/auth.service';
import { DepartmentLookup } from '../../../../core/auth/department-lookup';
import { SignUpFormComponent } from '../../components/sign-up-form/sign-up-form.component';
import { SignUpFormValue } from '../../models/sign-up-form-value';

/** Страница регистрации сотрудника. */
@Component({
  imports: [SignUpFormComponent, RouterLink],
  selector: 'app-sign-up-page',
  styleUrl: './sign-up-page.component.scss',
  templateUrl: './sign-up-page.component.html',
})
export class SignUpPageComponent {
  /** HTTP-клиент для справочника подразделений. */
  private readonly http = inject(HttpClient);

  /** Сервис аутентификации. */
  private readonly auth = inject(AuthService);

  /** Роутер приложения. */
  private readonly router = inject(Router);

  /** Справочник подразделений. */
  protected readonly departments = signal<DepartmentLookup[]>([]);

  /** Признак выполнения запроса. */
  protected readonly loading = signal(false);

  /** Текст ошибки или null. */
  protected readonly error = signal<string | null>(null);

  constructor() {
    this.http.get<DepartmentLookup[]>(`${environment.apiBaseUrl}/api/department/`).subscribe({
      next: (list) => this.departments.set(list),
      error: () => this.departments.set([]),
    });
  }

  /**
   * Обработчик отправки формы регистрации: создаёт аккаунт и выполняет вход.
   * @param value Значения формы регистрации.
   */
  protected onSignUp(value: SignUpFormValue): void {
    this.loading.set(true);
    this.error.set(null);

    this.auth.signUp(value).subscribe({
      next: () =>
        this.auth.signIn({ email: value.email, password: value.password }).subscribe({
          next: () => void this.router.navigate(['/overview']),
          error: (err: ApiError) => {
            this.error.set(err.message);
            this.loading.set(false);
          },
        }),
      error: (err: ApiError) => {
        this.error.set(err.message);
        this.loading.set(false);
      },
    });
  }
}
