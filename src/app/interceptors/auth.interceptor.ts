import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { API_URL } from '../services/api-base';
import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const accessToken = inject(AuthService).currentUser()?.accessToken;
  if (!accessToken || !request.url.startsWith(`${API_URL}/`)) return next(request);
  return next(request.clone({
    setHeaders: { Authorization: `Bearer ${accessToken}` },
  }));
};
