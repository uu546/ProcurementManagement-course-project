import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { BehaviorSubject, Observable, catchError, firstValueFrom, map, tap, throwError } from 'rxjs';
import { environment } from '../../../environments/environment.development';
import { mapHttpError } from '../api/api-error';
import { decodeJwt } from '../jwt/decode-jwt';
import { TokenStorage } from './token-storage';
import { Session } from './models/session';
import { SignInInput } from './models/sign-in-input';
import { SignUpInput } from './models/sign-up-input';
import { TokenOutput } from './models/token-output';

/** Сервис аутентификации: сессия на BehaviorSubject, single-flight refresh. */
@Injectable({ providedIn: 'root' })
export class AuthService {
  /** HTTP-клиент. */
  private readonly _http = inject(HttpClient);

  /** Хранилище сессии. */
  private readonly _storage = inject(TokenStorage);

  /** Роутер приложения. */
  private readonly _router = inject(Router);

  /** Источник состояния сессии. */
  private readonly _sessionSubject$ = new BehaviorSubject<Session | null>(this._storage.read());

  /** Общий in-flight refresh для параллельных 401. */
  private _refreshInFlight: Promise<Session> | null = null;

  /** Поток сессии для подписки компонентами. */
  readonly session$ = this._sessionSubject$.asObservable();

  /**
   * Метод получает текущую сессию синхронно.
   * @returns Сессия или null.
   */
  getSession(): Session | null {
    return this._sessionSubject$.value;
  }

  /**
   * Метод проверяет наличие активной сессии.
   * @returns Признак авторизации.
   */
  isAuthenticated(): boolean {
    return this._sessionSubject$.value !== null;
  }

  /**
   * Метод проверяет наличие роли у текущего пользователя.
   * @param role Название роли.
   * @returns Признак наличия роли.
   */
  hasRole(role: string): boolean {
    return this._sessionSubject$.value?.roles.includes(role) ?? false;
  }

  /**
   * Метод выполняет вход и сохраняет сессию.
   * @param input Входная модель аутентификации пользователя.
   * @returns Поток сессии.
   */
  signIn(input: SignInInput): Observable<Session> {
    return this._http.post<TokenOutput>(`${environment.apiBaseUrl}/api/account/signin`, input).pipe(
      map((tokens) => this.toSession(tokens)),
      tap((session) => this.persist(session)),
      catchError((e) => throwError(() => mapHttpError(e))),
    );
  }

  /**
   * Метод регистрирует сотрудника.
   * @param input Входная модель регистрации сотрудника.
   * @returns Поток результата регистрации.
   */
  signUp(input: SignUpInput): Observable<unknown> {
    return this._http
      .post(`${environment.apiBaseUrl}/api/account/signup`, input)
      .pipe(catchError((e) => throwError(() => mapHttpError(e))));
  }

  /**
   * Метод обновляет пару токенов; параллельные вызовы ждут один общий запрос.
   * @returns Промис новой сессии.
   */
  refreshOnce(): Promise<Session> {
    if (this._refreshInFlight) {
      return this._refreshInFlight;
    }

    const current = this._sessionSubject$.value;
    if (!current) {
      return Promise.reject(mapHttpError({ status: 401 } as never));
    }

    this._refreshInFlight = firstValueFrom(
      this._http
        .post<TokenOutput>(`${environment.apiBaseUrl}/api/account/refresh-token`, {
          accessToken: current.accessToken,
          refreshToken: current.refreshToken,
        })
        .pipe(
          map((tokens) => this.toSession(tokens)),
          tap((session) => this.persist(session)),
        ),
    )
      .catch((e) => {
        this.clear();
        void this._router.navigate(['/sign-in']);
        throw mapHttpError(e);
      })
      .finally(() => {
        this._refreshInFlight = null;
      });

    return this._refreshInFlight;
  }

  /** Метод отзывает refresh-токен и очищает сессию. */
  logout(): void {
    const token = this._sessionSubject$.value?.accessToken;
    if (token) {
      this._http.post(`${environment.apiBaseUrl}/api/account/logout`, {}).subscribe({ error: () => undefined });
    }

    this.clear();
    void this._router.navigate(['/sign-in']);
  }

  /**
   * Метод собирает сессию из пары токенов и claims access-токена.
   * @param tokens Выходная модель пары токенов.
   * @returns Сессия пользователя.
   */
  private toSession(tokens: TokenOutput): Session {
    const payload = decodeJwt(tokens.accessToken) ?? {};
    const roles = Array.isArray(payload.role) ? payload.role : payload.role ? [payload.role] : [];

    return {
      accessToken: tokens.accessToken,
      refreshToken: tokens.refreshToken,
      userId: Number(payload.sub ?? 0),
      email: payload.email ?? '',
      fullName: payload.user_full_name?.trim() ?? '',
      departmentId: Number(payload.department_id ?? 0),
      departmentName: payload.department_name ?? '',
      roles,
      expiresAt: (payload.exp ?? 0) * 1000,
    };
  }

  /**
   * Метод публикует и сохраняет сессию.
   * @param session Сессия пользователя.
   */
  private persist(session: Session): void {
    this._sessionSubject$.next(session);
    this._storage.write(session);
  }

  /** Метод очищает состояние и хранилище сессии. */
  private clear(): void {
    this._sessionSubject$.next(null);
    this._storage.clear();
  }
}
