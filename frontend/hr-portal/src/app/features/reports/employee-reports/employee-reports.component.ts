import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-employee-reports',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="employee-reports">
      <h2>Employee Reports</h2>
      <p>Employee analytics and reports will be displayed here.</p>
    </div>
  `,
  styles: [`
    .employee-reports { padding: 20px; }
  `]
})
export class EmployeeReportsComponent {}
