import { Routes } from '@angular/router';

export const organizationRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./organization.component').then(c => c.OrganizationComponent)
  },
  {
    path: 'departments',
    loadComponent: () => import('./departments/departments.component').then(c => c.DepartmentsComponent)
  },
  {
    path: 'job-titles',
    loadComponent: () => import('./job-titles/job-titles.component').then(c => c.JobTitlesComponent)
  },
  {
    path: 'locations',
    loadComponent: () => import('./locations/locations.component').then(c => c.LocationsComponent)
  },
  {
    path: 'shifts',
    loadComponent: () => import('./shifts/shifts.component').then(c => c.ShiftsComponent)
  }
];
