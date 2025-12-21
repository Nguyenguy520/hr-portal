import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-job-titles',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="job-titles">
      <h2>Job Titles</h2>
      <div class="job-titles-grid">
        <div *ngFor="let title of jobTitles" class="title-card">
          <h3>{{ title.title }}</h3>
          <p>{{ title.description }}</p>
          <p>Department: {{ title.departmentName }}</p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .job-titles { padding: 20px; }
    .job-titles-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(300px, 1fr)); gap: 20px; }
    .title-card { padding: 15px; border: 1px solid #ddd; border-radius: 8px; }
  `]
})
export class JobTitlesComponent {
  jobTitles: any[] = [];
}
