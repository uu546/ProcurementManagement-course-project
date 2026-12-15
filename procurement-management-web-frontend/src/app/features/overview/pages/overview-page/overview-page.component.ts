import { Component, computed, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ApiError } from '../../../../core/api/api-error';
import { AuthService } from '../../../../core/auth/auth.service';

/** Страница обзора: данные сессии и управление токенами. */
@Component({
  imports: [],
  selector: 'app-overview-page',
  styleUrl: './overview-page.component.scss',
  templateUrl: './overview-page.component.html',
})
export class OverviewPageComponent {
  /** Сервис аутентификации. */
  protected readonly auth = inject(AuthService);

  /** Сессия пользователя как сигнал компонента. */
  protected readonly session = toSignal(this.auth.session$, { initialValue: this.auth.getSession() });

  /** Признак выполнения обновления токенов. */
  protected readonly refreshing = signal(false);

  /** Текст успешного уведомления или null. */
  protected readonly notice = signal<string | null>(null);

  /** Текст ошибки или null. */
  protected readonly error = signal<string | null>(null);

  /** Остаток срока действия access token в минутах. */
  protected readonly expiresInMinutes = computed(() => {
    const session = this.session();
    return session ? Math.max(0, Math.round((session.expiresAt - Date.now()) / 60000)) : 0;
  });

  /** Отображаемое название роли текущего пользователя. */
  protected readonly roleLabel = computed(() =>
    this.auth.hasRole('DepartmentManager') ? 'Менеджер отдела' : 'Сотрудник отдела',
  );

  /** Обработчик ручного обновления пары токенов. */
  protected onRefreshTokens(): void {
    this.refreshing.set(true);
    this.notice.set(null);
    this.error.set(null);

    this.auth
      .refreshOnce()
      .then(() => this.notice.set('Пара токенов обновлена, refresh ротирован.'))
      .catch((err: ApiError) => this.error.set(err.message))
      .finally(() => this.refreshing.set(false));
  }

  /** Обработчик выхода из аккаунта. */
  protected onLogout(): void {
    this.auth.logout();
  }
}
