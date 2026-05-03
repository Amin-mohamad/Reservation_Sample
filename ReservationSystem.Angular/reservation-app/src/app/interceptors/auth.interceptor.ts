import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';
import { throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const token = auth.token;

  let modifiedReq = req;

  if (token) {
    modifiedReq = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });
  }

  return next(modifiedReq).pipe(
    catchError((error: HttpErrorResponse) => {

      // 409 — Concurrency Conflict
      if (error.status === 409) {
        alert('A concurrency conflict occurred. Please refresh and try again.');
      }

      // 400 — BusinessException (پیغام تجاری از backend)
      if (error.status === 400 && error.error?.error) {
        alert(error.error.error);
      }

      // سایر خطاها
      return throwError(() => error);
    })
  );
};
