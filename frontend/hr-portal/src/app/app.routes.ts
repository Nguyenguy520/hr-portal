import { Routes } from '@angular/router';
import { AuthGuard } from './core/guards/auth.guard';
import { RoleGuard } from './core/guards/role.guard';

export const routes: Routes = [
  {
    path: '',
    redirectTo: '/dashboard',
    pathMatch: 'full'
  },
  {
    path: 'auth',
    loadChildren: () => import('./features/auth/auth.routes').then(m => m.authRoutes)
  },
  {
    path: 'dashboard',
    loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent),
    canActivate: [AuthGuard]
  },
  {
    path: 'employees',
    loadChildren: () => import('./features/employees/employees.routes').then(m => m.employeesRoutes),
    canActivate: [AuthGuard]
  },
  {
    path: 'organization',
    loadChildren: () => import('./features/organization/organization.routes').then(m => m.organizationRoutes),
    canActivate: [AuthGuard, RoleGuard],
    data: { requiredRole: 'HR' }
  },
  {
    path: 'leave',
    loadChildren: () => import('./features/leave/leave.routes').then(m => m.leaveRoutes),
    canActivate: [AuthGuard]
  },
  {
    path: 'attendance',
    loadChildren: () => import('./features/attendance/attendance.routes').then(m => m.attendanceRoutes),
    canActivate: [AuthGuard]
  },
  {
    path: 'timesheets',
    loadChildren: () => import('./features/timesheets/timesheets.routes').then(m => m.timesheetsRoutes),
    canActivate: [AuthGuard]
  },
  {
    path: 'payroll',
    loadChildren: () => import('./features/payroll/payroll.routes').then(m => m.payrollRoutes),
    canActivate: [AuthGuard]
  },
  {
    path: 'performance',
    loadChildren: () => import('./features/performance/performance.routes').then(m => m.performanceRoutes),
    canActivate: [AuthGuard]
  },
  {
    path: 'recruitment',
    loadChildren: () => import('./features/recruitment/recruitment.routes').then(m => m.recruitmentRoutes),
    canActivate: [AuthGuard, RoleGuard],
    data: { requiredPermission: 'Recruitment.Manage' }
  },
  {
    path: 'documents',
    loadChildren: () => import('./features/documents/documents.routes').then(m => m.documentsRoutes),
    canActivate: [AuthGuard]
  },
  {
    path: 'reports',
    loadChildren: () => import('./features/reports/reports.routes').then(m => m.reportsRoutes),
    canActivate: [AuthGuard, RoleGuard],
    data: { requiredRole: 'HR' }
  },
  {
    path: '**',
    redirectTo: '/dashboard'
  }
];
