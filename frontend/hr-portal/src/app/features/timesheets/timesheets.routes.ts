import { Routes } from '@angular/router';

export const timesheetsRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./timesheets.component').then(c => c.TimesheetsComponent)
  },
  {
    path: 'my',
    loadComponent: () => import('./my-timesheets/my-timesheets.component').then(c => c.MyTimesheetsComponent)
  },
  {
    path: 'create',
    loadComponent: () => import('./create-timesheet/create-timesheet.component').then(c => c.CreateTimesheetComponent)
  },
  {
    path: 'approve',
    loadComponent: () => import('./approve-timesheets/approve-timesheets.component').then(c => c.ApproveTimesheetsComponent)
  }
];
