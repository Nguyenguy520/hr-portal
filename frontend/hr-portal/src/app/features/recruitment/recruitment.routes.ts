import { Routes } from '@angular/router';

export const recruitmentRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./recruitment.component').then(c => c.RecruitmentComponent)
  },
  {
    path: 'jobs',
    loadComponent: () => import('./jobs/jobs.component').then(c => c.JobsComponent)
  },
  {
    path: 'applications',
    loadComponent: () => import('./applications/applications.component').then(c => c.ApplicationsComponent)
  }
];
