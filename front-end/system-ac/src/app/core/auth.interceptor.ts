import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { API_BASE_URL, SYSTEM_API_BASE_URL, TENANT_ID } from './api.config';
import { AuthService } from './auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const isAuthApi = req.url.startsWith(API_BASE_URL);
  const isSystemApi = req.url.startsWith(SYSTEM_API_BASE_URL);
  if (!isAuthApi && !isSystemApi) return next(req);

  const auth = inject(AuthService);
  const router = inject(Router);
  const token = auth.token();

  const headers: Record<string, string> = { 
    'X-Tenant-Code': TENANT_ID ,
    'Accept-Language': 'es-PE'
  };
  if (token) headers['Authorization'] = `Bearer ${token}`;

  return next(req.clone({ setHeaders: headers })).pipe(
    catchError((err: HttpErrorResponse) => {
      const isAuthCall = isAuthApi && req.url.startsWith(`${API_BASE_URL}/auth/`);
      if (err.status === 401 && !isAuthCall) {
        auth.clear();
        router.navigate(['/login']);
      }
      return throwError(() => err);
    }),
  );
};
