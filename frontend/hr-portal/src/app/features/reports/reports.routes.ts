import { Routes } from '@angular/router';

export const reportsRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./reports.component').then(c => c.ReportsComponent)
  },
  {
    path: 'employee',
    loadComponent: () => import('./employee-reports/employee-reports.component').then(c => c.EmployeeReportsComponent)
  },
  {
    path: 'attendance',
    loadComponent: () => import('./attendance-reports/attendance-reports.component').then(c => c.AttendanceReportsComponent)
  },
  {
    path: 'payroll',
    loadComponent: () => import('./payroll-reports/payroll-reports.component').then(c => c.PayrollReportsComponent)
  }
];
