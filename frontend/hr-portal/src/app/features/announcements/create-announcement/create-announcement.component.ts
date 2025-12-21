import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-create-announcement',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="create-announcement">
      <h2>Create Announcement</h2>
      <p>Announcement creation form will be displayed here.</p>
    </div>
  `,
  styles: [`
    .create-announcement { padding: 20px; }
  `]
})
export class CreateAnnouncementComponent {}
