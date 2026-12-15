/** Выходная модель пары токенов. */
export interface TokenOutput {
  /** Access token (JWT). */
  accessToken: string;

  /** Refresh-токен. */
  refreshToken: string;
}
