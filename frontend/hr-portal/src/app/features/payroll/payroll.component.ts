import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-payroll',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="payroll">
      <h2>Payroll Management</h2>
      <div class="nav-cards">
        <a routerLink="run" class="nav-card">
          <h3>Run Payroll</h3>
          <p>Process monthly payroll</p>
        </a>
        <a routerLink="reports" class="nav-card">
          <h3>Payroll Reports</h3>
          <p>View payroll reports</p>
        </a>
      </div>
    </div>
  `,
  styles: [`
    .payroll { padding: 20px; }
    .nav-cards { display: grid; grid-template-columns: repeat(auto-fit, minmax(250px, 1fr)); gap: 20px; }
    .nav-card { padding: 20px; border: 1px solid #ddd; border-radius: 8px; text-decoration: none; color: inherit; }
    .nav-card:hover { background: #f5f5f5; }
  `]
})
export class PayrollComponent {}
