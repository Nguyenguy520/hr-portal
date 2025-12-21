import { Routes } from '@angular/router';

export const documentsRoutes: Routes = [
  {
    path: '',
    loadComponent: () => import('./documents.component').then(c => c.DocumentsComponent)
  },
  {
    path: 'upload',
    loadComponent: () => import('./upload/upload-document.component').then(c => c.UploadDocumentComponent)
  },
  {
    path: 'templates',
    loadComponent: () => import('./templates/document-templates.component').then(c => c.DocumentTemplatesComponent)
  }
];
