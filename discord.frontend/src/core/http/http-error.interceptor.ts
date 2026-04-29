import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';

import { AuthService } from '../services/auth.service';

export const httpErrorInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  return next(req).pipe(
    catchError((error: unknown) => {
      if (error instanceof HttpErrorResponse) {
        const isAuthRequest = req.url.includes('/api/auth/');
        const isAlreadyOnSignin = router.url.startsWith('/auth/signin');

        if (error.status === 401 && !isAuthRequest && !isAlreadyOnSignin) {
          auth.logout();
          router.navigate(['/auth/signin']);
        }
        return throwError(() => error);
      }

      return throwError(() => new Error('Unexpected HTTP error'));
    }),
  );
};

