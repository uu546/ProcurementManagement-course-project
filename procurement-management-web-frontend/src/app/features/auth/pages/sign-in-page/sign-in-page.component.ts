import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { ApiError } from '../../../../core/api/api-error';
import { AuthService } from '../../../../core/auth/auth.service';
import { SignInFormComponent } from '../../components/sign-in-form/sign-in-form.component';
import { SignInFormValue } from '../../models/sign-in-form-value';

/** Страница входа в систему. */
@Component({
  imports: [SignInFormComponent, RouterLink],
  selector: 'app-sign-in-page',
  styleUrl: './sign-in-page.component.scss',
  templateUrl: './sign-in-page.component.html',
})
export class SignInPageComponent {
  /** Сервис аутентификации. */
  private readonly _auth = inject(AuthService);

  /** Роутер приложения. */
  private readonly _router = inject(Router);

  /** Признак выполнения запроса. */
  protected readonly loading = signal(false);

  /** Текст ошибки или null. */
  protected readonly error = signal<string | null>(null);

  /**
   * Обработчик отправки формы входа.
   * @param value Значения формы входа.
   */
  protected onSignIn(value: SignInFormValue): void {
    this.loading.set(true);
    this.error.set(null);

    this._auth.signIn(value).subscribe({
      next: () => void this._router.navigate(['/overview']),
      error: (err: ApiError) => {
        this.error.set(err.message);
        this.loading.set(false);
      },
    });
  }
}
