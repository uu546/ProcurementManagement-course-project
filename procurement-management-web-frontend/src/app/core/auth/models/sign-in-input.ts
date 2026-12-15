/** Входная модель аутентификации пользователя. */
export interface SignInInput {
  /** Email пользователя. */
  email: string;

  /** Пароль. */
  password: string;
}
