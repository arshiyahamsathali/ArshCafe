import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthService } from './auth.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  // login / register / refresh / logout calls are never retried
  const isAuthCall = req.url.includes('/api/auth/');

  return next(req).pipe(
    catchError((err: HttpErrorResponse) => {
      if (err.status !== 401 || isAuthCall) {
        return throwError(() => err);
      }

      // no refresh token stored: just log out
      if (!auth.getRefreshToken()) {
        auth.logout();
        router.navigate(['/login']);
        return throwError(() => err);
      }

      // try to get a new access token, then repeat the request that failed
      return auth.refresh().pipe(
        catchError(() => {
          auth.logout();
          router.navigate(['/login']);
          return throwError(() => err);
        }),
        switchMap(res =>
          next(req.clone({ setHeaders: { Authorization: `Bearer ${res.token}` } }))
        )
      );
    })
  );
};