import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from './services/Auth/auth.service';
import { Router } from '@angular/router';

export const authInterceptor: HttpInterceptorFn = (req, next) => {

  const authService = inject(AuthService);
  const router = inject(Router);

  const token = localStorage.getItem('accesstokenKey');
  if (token) {
const expiry = authService.getTokenExpiration(token); 
if (Date.now() > expiry) { 
  alert('Token expired. Please log in again.'); 
  authService.clearToken(); 
  return next(req); 

}
    req = req.clone({
      setHeaders: { Authorization: `Bearer ${token}` }
    });
  }
  return next(req);
};
