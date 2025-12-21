import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-leave',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="leave">
      <h2>Leave Management</h2>
      <div class="nav-cards">
        <a routerLink="list" class="nav-card">
          <h3>Leave Requests</h3>
          <p>View all leave requests</p>
        </a>
        <a routerLink="create" class="nav-card">
          <h3>Request Leave</h3>
          <p>Submit new leave request</p>
        </a>
        <a routerLink="balances" class="nav-card">
          <h3>Leave Balances</h3>
          <p>Check leave balances</p>
        </a>
        <a routerLink="approve" class="nav-card">
          <h3>Approve Requests</h3>
          <p>Approve pending requests</p>
        </a>
      </div>
    </div>
  `,
  styles: [`
    .leave { padding: 20px; }
    .nav-cards { display: grid; grid-template-columns: repeat(auto-fit, minmax(250px, 1fr)); gap: 20px; }
    .nav-card { padding: 20px; border: 1px solid #ddd; border-radius: 8px; text-decoration: none; color: inherit; }
    .nav-card:hover { background: #f5f5f5; }
  `]
})
export class LeaveComponent {}
