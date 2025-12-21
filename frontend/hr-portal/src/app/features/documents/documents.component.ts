import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-documents',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="documents">
      <h2>Document Management</h2>
      <div class="nav-cards">
        <a routerLink="upload" class="nav-card">
          <h3>Upload Document</h3>
          <p>Upload new documents</p>
        </a>
        <a routerLink="templates" class="nav-card">
          <h3>Templates</h3>
          <p>Manage document templates</p>
        </a>
      </div>
    </div>
  `,
  styles: [`
    .documents { padding: 20px; }
    .nav-cards { display: grid; grid-template-columns: repeat(auto-fit, minmax(250px, 1fr)); gap: 20px; }
    .nav-card { padding: 20px; border: 1px solid #ddd; border-radius: 8px; text-decoration: none; color: inherit; }
    .nav-card:hover { background: #f5f5f5; }
  `]
})
export class DocumentsComponent {}
