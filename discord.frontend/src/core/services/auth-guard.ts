import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';
import { inject } from '@angular/core';
import { catchError, map, of } from 'rxjs';

export const authGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if(authService.user()) return true;
  
  return authService.isAuthenticated().pipe(
    map((response) => {
      if (response.isSuccess) {
        authService.user.set(response.user);
        return true;
      }
      return router.createUrlTree(['/auth/signin']);
    }),
    catchError((response) => {
      return of(router.createUrlTree(['/auth/signin']));
    })
  );
};
