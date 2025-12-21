import { Routes } from '@angular/router';

export const attendanceRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./attendance.component').then(c => c.AttendanceComponent)
  },
  {
    path: 'clock-in-out',
    loadComponent: () => import('./clock-in-out/clock-in-out.component').then(c => c.ClockInOutComponent)
  },
  {
    path: 'reports',
    loadComponent: () => import('./reports/attendance-reports.component').then(c => c.AttendanceReportsComponent)
  }
];
