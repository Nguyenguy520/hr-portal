import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-applications',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="applications">
      <h2>Job Applications</h2>
      <p>Job application management will be displayed here.</p>
    </div>
  `,
  styles: [`
    .applications { padding: 20px; }
  `]
})
export class ApplicationsComponent {}
