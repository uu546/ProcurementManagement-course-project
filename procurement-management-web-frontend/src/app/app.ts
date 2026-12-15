import { Component, computed, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { RouterOutlet } from '@angular/router';
import { AuthService } from './core/auth/auth.service';
import { HeaderComponent } from './shared/components/header/header.component';

/** Корневой компонент приложения: сетка шапка / контент / подвал. */
@Component({
  imports: [RouterOutlet, HeaderComponent],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
})
export class App {
  /** Сервис аутентификации. */
  protected readonly auth = inject(AuthService);

  /** Сессия пользователя как сигнал компонента. */
  protected readonly session = toSignal(this.auth.session$, { initialValue: this.auth.getSession() });

  /** Признак авторизации для видимости шапки и отступа контента. */
  protected readonly isAuthenticated = computed(() => this.session() !== null);
}
