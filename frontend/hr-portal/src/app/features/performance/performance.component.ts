import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-performance',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="performance">
      <h2>Performance Management</h2>
      <div class="nav-cards">
        <a routerLink="reviews" class="nav-card">
          <h3>Performance Reviews</h3>
          <p>Manage employee reviews</p>
        </a>
        <a routerLink="goals" class="nav-card">
          <h3>Goals & Objectives</h3>
          <p>Set and track goals</p>
        </a>
      </div>
    </div>
  `,
  styles: [`
    .performance { padding: 20px; }
    .nav-cards { display: grid; grid-template-columns: repeat(auto-fit, minmax(250px, 1fr)); gap: 20px; }
    .nav-card { padding: 20px; border: 1px solid #ddd; border-radius: 8px; text-decoration: none; color: inherit; }
    .nav-card:hover { background: #f5f5f5; }
  `]
})
export class PerformanceComponent {}
