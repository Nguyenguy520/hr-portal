import { Routes } from '@angular/router';

export const performanceRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./performance.component').then(c => c.PerformanceComponent)
  },
  {
    path: 'reviews',
    loadComponent: () => import('./reviews/reviews.component').then(c => c.ReviewsComponent)
  },
  {
    path: 'goals',
    loadComponent: () => import('./goals/goals.component').then(c => c.GoalsComponent)
  }
];
