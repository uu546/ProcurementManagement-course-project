/** Значения формы регистрации сотрудника. */
export interface SignUpFormValue {
  /** Email пользователя. */
  email: string;

  /** Пароль. */
  password: string;

  /** Подтверждение пароля. */
  passwordConfirm: string;

  /** Имя пользователя. */
  firstName: string;

  /** Фамилия пользователя. */
  lastName: string;

  /** FK на отдел пользователя. */
  departmentId: number;
}
