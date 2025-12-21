import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="reports">
      <h2>Reports</h2>
      <div class="nav-cards">
        <a routerLink="employee" class="nav-card">
          <h3>Employee Reports</h3>
          <p>Employee analytics</p>
        </a>
        <a routerLink="attendance" class="nav-card">
          <h3>Attendance Reports</h3>
          <p>Attendance analytics</p>
        </a>
        <a routerLink="payroll" class="nav-card">
          <h3>Payroll Reports</h3>
          <p>Payroll analytics</p>
        </a>
      </div>
    </div>
  `,
  styles: [`
    .reports { padding: 20px; }
    .nav-cards { display: grid; grid-template-columns: repeat(auto-fit, minmax(250px, 1fr)); gap: 20px; }
    .nav-card { padding: 20px; border: 1px solid #ddd; border-radius: 8px; text-decoration: none; color: inherit; }
    .nav-card:hover { background: #f5f5f5; }
  `]
})
export class ReportsComponent {}
