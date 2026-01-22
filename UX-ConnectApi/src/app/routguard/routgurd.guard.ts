import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/Auth/auth.service';
import { inject, Injectable } from '@angular/core';


export const routgurdGuard: CanActivateFn = (route, state) => {
  const auth = inject(AuthService);
  const router = inject(Router);
  if (auth.isAuthenticated()) {

    const expectedRoles = route.data['roles'] as string[];;

    const userRoles = auth.getRole();

    const hasAccess = userRoles ? expectedRoles.includes(userRoles) : false;
    if (hasAccess) {
      return true;
    } else {
      router.navigate(['/unauthorized']); 
      return false;
    }
    return true;
  }
  router.navigate(['/login']); return false;

};
