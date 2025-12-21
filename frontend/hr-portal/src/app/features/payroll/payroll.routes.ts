import { Routes } from '@angular/router';

export const payrollRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./payroll.component').then(c => c.PayrollComponent)
  },
  {
    path: 'payslips',
    loadComponent: () => import('./payslips/payslips.component').then(c => c.PayslipsComponent)
  },
  {
    path: 'run',
    loadComponent: () => import('./run-payroll/run-payroll.component').then(c => c.RunPayrollComponent)
  },
  {
    path: 'reports',
    loadComponent: () => import('./payroll-reports/payroll-reports.component').then(c => c.PayrollReportsComponent)
  }
];
