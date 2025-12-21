import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-announcements',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="announcements">
      <h2>Announcements</h2>
      <div class="nav-cards">
        <a routerLink="create" class="nav-card">
          <h3>Create Announcement</h3>
          <p>Post new announcement</p>
        </a>
      </div>
      <div class="announcements-list">
        <div *ngFor="let announcement of announcements" class="announcement-card">
          <h3>{{ announcement.title }}</h3>
          <p>{{ announcement.content }}</p>
          <small>{{ announcement.createdAt | date }}</small>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .announcements { padding: 20px; }
    .nav-cards { display: grid; grid-template-columns: repeat(auto-fit, minmax(250px, 1fr)); gap: 20px; margin-bottom: 30px; }
    .nav-card { padding: 20px; border: 1px solid #ddd; border-radius: 8px; text-decoration: none; color: inherit; }
    .nav-card:hover { background: #f5f5f5; }
    .announcements-list { display: flex; flex-direction: column; gap: 15px; }
    .announcement-card { padding: 15px; border: 1px solid #ddd; border-radius: 8px; }
  `]
})
export class AnnouncementsComponent {
  announcements: any[] = [];
}
