import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-recruitment',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="recruitment">
      <h2>Recruitment Management</h2>
      <div class="nav-cards">
        <a routerLink="jobs" class="nav-card">
          <h3>Job Postings</h3>
          <p>Manage job openings</p>
        </a>
        <a routerLink="applications" class="nav-card">
          <h3>Applications</h3>
          <p>Review job applications</p>
        </a>
      </div>
    </div>
  `,
  styles: [`
    .recruitment { padding: 20px; }
    .nav-cards { display: grid; grid-template-columns: repeat(auto-fit, minmax(250px, 1fr)); gap: 20px; }
    .nav-card { padding: 20px; border: 1px solid #ddd; border-radius: 8px; text-decoration: none; color: inherit; }
    .nav-card:hover { background: #f5f5f5; }
  `]
})
export class RecruitmentComponent {}
