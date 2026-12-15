import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, from, switchMap, throwError } from 'rxjs';
import { AuthService } from '../auth/auth.service';
import { mapHttpError } from './api-error';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const isAccountUrl = req.url.includes('/api/account/');
  const session = auth.getSession();

  const authorized =
    session && !isAccountUrl ? req.clone({ setHeaders: { Authorization: `Bearer ${session.accessToken}` } }) : req;

  return next(authorized).pipe(
    catchError((err: unknown) => {
      const status = err instanceof HttpErrorResponse ? err.status : 0;

      if (status === 401 && !isAccountUrl && session) {
        return from(auth.refreshOnce()).pipe(
          switchMap((fresh) => next(req.clone({ setHeaders: { Authorization: `Bearer ${fresh.accessToken}` } }))),
          catchError((e) => throwError(() => mapHttpError(e))),
        );
      }

      return throwError(() => mapHttpError(err));
    }),
  );
};
