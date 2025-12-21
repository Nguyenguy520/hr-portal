import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-timesheets',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="timesheets">
      <h2>Timesheet Management</h2>
      <div class="nav-cards">
        <a routerLink="create" class="nav-card">
          <h3>Create Timesheet</h3>
          <p>Submit weekly timesheet</p>
        </a>
        <a routerLink="approve" class="nav-card">
          <h3>Approve Timesheets</h3>
          <p>Review and approve timesheets</p>
        </a>
      </div>
    </div>
  `,
  styles: [`
    .timesheets { padding: 20px; }
    .nav-cards { display: grid; grid-template-columns: repeat(auto-fit, minmax(250px, 1fr)); gap: 20px; }
    .nav-card { padding: 20px; border: 1px solid #ddd; border-radius: 8px; text-decoration: none; color: inherit; }
    .nav-card:hover { background: #f5f5f5; }
  `]
})
export class TimesheetsComponent {}
