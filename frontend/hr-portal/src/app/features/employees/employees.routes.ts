import { Routes } from '@angular/router';
import { RoleGuard } from '../../core/guards/role.guard';

export const employeesRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./employee-list/employee-list.component').then(m => m.EmployeeListComponent)
  },
  {
    path: 'create',
    loadComponent: () => import('./employee-form/employee-form.component').then(m => m.EmployeeFormComponent),
    canActivate: [RoleGuard],
    data: { requiredPermission: 'Employees.Write' }
  },
  {
    path: ':id',
    loadComponent: () => import('./employee-detail/employee-detail.component').then(m => m.EmployeeDetailComponent)
  },
  {
    path: ':id/edit',
    loadComponent: () => import('./employee-form/employee-form.component').then(m => m.EmployeeFormComponent),
    canActivate: [RoleGuard],
    data: { requiredPermission: 'Employees.Write' }
  }
];
