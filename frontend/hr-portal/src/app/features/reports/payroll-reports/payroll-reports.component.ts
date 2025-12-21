import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-payroll-reports',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="payroll-reports">
      <h2>Payroll Reports</h2>
      <p>Payroll analytics and reports will be displayed here.</p>
    </div>
  `,
  styles: [`
    .payroll-reports { padding: 20px; }
  `]
})
export class PayrollReportsComponent {}
