/** Сессия пользователя: токены и данные из claims access-токена. */
export interface Session {
  /** Access token (JWT). */
  accessToken: string;

  /** Refresh-токен. */
  refreshToken: string;

  /** Id пользователя. */
  userId: number;

  /** Email пользователя. */
  email: string;

  /** ФИО пользователя. */
  fullName: string;

  /** FK на отдел пользователя. */
  departmentId: number;

  departmentName: string;

  /** Роли пользователя. */
  roles: string[];

  /** Срок действия access token (UTC, миллисекунды). */
  expiresAt: number;
}
