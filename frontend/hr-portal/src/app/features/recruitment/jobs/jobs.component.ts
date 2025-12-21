import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-jobs',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="jobs">
      <h2>Job Postings</h2>
      <p>Job posting management will be displayed here.</p>
    </div>
  `,
  styles: [`
    .jobs { padding: 20px; }
  `]
})
export class JobsComponent {}
