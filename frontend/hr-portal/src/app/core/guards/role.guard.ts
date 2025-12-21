import { inject } from '@angular/core';
import { Router, type CanActivateFn } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const RoleGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (!authService.isAuthenticated()) {
    router.navigate(['/auth/login']);
    return false;
  }

  const requiredRole = route.data?.['requiredRole'];
  const requiredPermission = route.data?.['requiredPermission'];
  const requiredRoles = route.data?.['requiredRoles'];
  const requiredPermissions = route.data?.['requiredPermissions'];

  if (requiredRole && !authService.hasRole(requiredRole)) {
    router.navigate(['/unauthorized']);
    return false;
  }

  if (requiredPermission && !authService.hasPermission(requiredPermission)) {
    router.navigate(['/unauthorized']);
    return false;
  }

  if (requiredRoles && !authService.hasAnyRole(requiredRoles)) {
    router.navigate(['/unauthorized']);
    return false;
  }

  if (requiredPermissions && !authService.hasAnyPermission(requiredPermissions)) {
    router.navigate(['/unauthorized']);
    return false;
  }

  return true;
};
