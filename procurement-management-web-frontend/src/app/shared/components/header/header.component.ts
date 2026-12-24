import { Component, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';

/** Шапка приложения: бренд, навигация, данные пользователя и выход. */
@Component({
  imports: [RouterLink, RouterLinkActive],
  selector: 'app-header',
  styleUrl: './header.component.scss',
  templateUrl: './header.component.html',
})
export class HeaderComponent {
  /** Сервис аутентификации. */
  protected readonly auth = inject(AuthService);

  /** Сессия пользователя как сигнал компонента. */
  protected readonly session = toSignal(this.auth.session$, { initialValue: this.auth.getSession() });

  protected readonly isMenuOpen = signal<boolean>(false);

  onToggleMenu() {
    this.isMenuOpen.update((c) => !c);
  }

  /** Обработчик выхода из аккаунта. */
  protected onLogout(): void {
    this.auth.logout();
  }
}
