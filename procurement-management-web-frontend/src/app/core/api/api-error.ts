import { HttpErrorResponse } from '@angular/common/http';

export class ApiError extends Error {
  constructor(
    message: string,
    readonly status: number,
  ) {
      super(message);
      this.name = 'ApiError';
  }
}

const FALLBACK: Record<number, string> = {
  0: 'Сервер недоступен. Проверьте, что API запущен.',
  400: 'Некорректные данные запроса.',
  401: 'Сессия истекла. Войдите снова.',
  403: 'Недостаточно прав для операции.',
  404: 'Запись не найдена.',
  409: 'Конфликт: запись уже изменена или используется.',
  500: 'Внутренняя ошибка сервера.',
};

export function mapHttpError(err: unknown): ApiError {
  if (err instanceof ApiError) return err;

  if (err instanceof HttpErrorResponse) {
    const detail =
      (err.error as { detail?: string; title?: string } | null)?.detail ??
      (typeof err.error === 'string' && err.error ? err.error : null);
      
    return new ApiError(detail ?? FALLBACK[err.status] ?? 'Неизвестная ошибка.', err.status);
  }

  return new ApiError('Неизвестная ошибка.', 0);
}
