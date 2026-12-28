import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

// any logged-in user
export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (auth.getToken()) {
    return true;
  }
  return router.createUrlTree(['/login']);
};

// Customers only.
export const customerGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.getToken()) {
    return router.createUrlTree(['/login']);
  }
  return auth.isCustomer() ? true : router.createUrlTree(['/']);
};

// Visitors and customers. Admin and Staff do not order, so they have no cart.
export const cartGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  return auth.isStaff() ? router.createUrlTree(['/']) : true;
};

// Admin only.
export const adminGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.getToken()) {
    return router.createUrlTree(['/login']);
  }
  return auth.role() === 'Admin' ? true : router.createUrlTree(['/']);
};

// Admin or Staff only. A logged-in Customer is sent back to the menu.
export const staffGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (!auth.getToken()) {
    return router.createUrlTree(['/login']);
  }
  return auth.isStaff() ? true : router.createUrlTree(['/']);
};
