import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-attendance',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="attendance">
      <h2>Attendance Management</h2>
      <div class="nav-cards">
        <a routerLink="clock-in-out" class="nav-card">
          <h3>Clock In/Out</h3>
          <p>Record attendance</p>
        </a>
        <a routerLink="reports" class="nav-card">
          <h3>Reports</h3>
          <p>View attendance reports</p>
        </a>
      </div>
    </div>
  `,
  styles: [`
    .attendance { padding: 20px; }
    .nav-cards { display: grid; grid-template-columns: repeat(auto-fit, minmax(250px, 1fr)); gap: 20px; }
    .nav-card { padding: 20px; border: 1px solid #ddd; border-radius: 8px; text-decoration: none; color: inherit; }
    .nav-card:hover { background: #f5f5f5; }
  `]
})
export class AttendanceComponent {}
