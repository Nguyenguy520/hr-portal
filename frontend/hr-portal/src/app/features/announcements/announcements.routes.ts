import { Routes } from '@angular/router';

export const announcementsRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./announcements.component').then(c => c.AnnouncementsComponent)
  },
  {
    path: 'create',
    loadComponent: () => import('./create-announcement/create-announcement.component').then(c => c.CreateAnnouncementComponent)
  }
];
