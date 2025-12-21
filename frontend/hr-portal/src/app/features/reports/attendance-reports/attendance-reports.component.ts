import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-attendance-reports',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="attendance-reports">
      <h2>Attendance Reports</h2>
      <p>Attendance analytics and reports will be displayed here.</p>
    </div>
  `,
  styles: [`
    .attendance-reports { padding: 20px; }
  `]
})
export class AttendanceReportsComponent {}
