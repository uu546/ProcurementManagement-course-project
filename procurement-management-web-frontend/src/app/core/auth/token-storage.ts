import { Injectable } from '@angular/core';
import { Session } from './models/session';

/** Ключ сессии в localStorage. */
const KEY = 'pmw.session';

/** Хранилище сессии в localStorage. */
@Injectable({ providedIn: 'root' })
export class TokenStorage {
  /**
   * Метод читает сессию из хранилища.
   * @returns Сессия или null.
   */
  read(): Session | null {
    try {
      const raw = localStorage.getItem(KEY);
      return raw ? (JSON.parse(raw) as Session) : null;
    } catch {
      return null;
    }
  }

  /**
   * Метод сохраняет сессию.
   * @param session Сессия пользователя.
   */
  write(session: Session): void {
    try {
      localStorage.setItem(KEY, JSON.stringify(session));
    } catch {
      /* приватный режим: сессия живёт только в памяти */
    }
  }

  /** Метод очищает хранилище сессии. */
  clear(): void {
    try {
      localStorage.removeItem(KEY);
    } catch {
      /* noop */
    }
  }
}
