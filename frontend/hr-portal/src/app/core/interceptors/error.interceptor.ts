import { inject } from '@angular/core';
import { HttpInterceptorFn, HttpErrorResponse, HttpEvent } from '@angular/common/http';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { catchError, throwError, Observable } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { LoadingService } from '../services/loading.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const toastr = inject(ToastrService);
  const authService = inject(AuthService);
  const loader = inject(LoadingService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      let errorMessage = 'An unexpected error occurred';

      if (error.error instanceof ErrorEvent) {
        // Client-side error
        errorMessage = error.error.message;
      } else {
        // Server-side error
        switch (error.status) {
          case 400:
            errorMessage = Array.isArray(error.error) ? error.error.join(', ') : error.error?.message || 'Bad request';
            break;
          case 401:
            // Try to refresh token
            if (req.url.includes('/refresh')) {
              authService.logout();
            } else {
              authService.refreshToken().subscribe({
                error: () => authService.logout()
              });
            }
            errorMessage = 'Unauthorized access';
            break;
          case 403:
            errorMessage = 'Access denied';
            router.navigate(['/unauthorized']);
            break;
          case 404:
            errorMessage = 'Resource not found';
            break;
          case 500:
            errorMessage = 'Internal server error';
            break;
          default:
            errorMessage = error.error?.message || `Error ${error.status}`;
        }
      }

      if (error.status !== 401) {
        toastr.error(errorMessage, 'Error');
      }

      // Safety: ensure global loader doesn't get stuck on failed requests
      loader.stop();
      return throwError(() => error);
    })
  );
};
