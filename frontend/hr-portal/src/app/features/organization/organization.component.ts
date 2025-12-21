import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-organization',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="organization">
      <h2>Organization Management</h2>
      <div class="nav-cards">
        <a routerLink="departments" class="nav-card">
          <h3>Departments</h3>
          <p>Manage company departments</p>
        </a>
        <a routerLink="job-titles" class="nav-card">
          <h3>Job Titles</h3>
          <p>Manage job positions</p>
        </a>
        <a routerLink="locations" class="nav-card">
          <h3>Locations</h3>
          <p>Manage office locations</p>
        </a>
        <a routerLink="shifts" class="nav-card">
          <h3>Shifts</h3>
          <p>Manage work shifts</p>
        </a>
      </div>
    </div>
  `,
  styles: [`
    .organization { padding: 20px; }
    .nav-cards { display: grid; grid-template-columns: repeat(auto-fit, minmax(250px, 1fr)); gap: 20px; }
    .nav-card { padding: 20px; border: 1px solid #ddd; border-radius: 8px; text-decoration: none; color: inherit; }
    .nav-card:hover { background: #f5f5f5; }
  `]
})
export class OrganizationComponent {}
