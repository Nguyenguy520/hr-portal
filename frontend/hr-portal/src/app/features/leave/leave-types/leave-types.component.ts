import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-leave-types',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="leave-types">
      <h2>Leave Types</h2>
      <p>Leave types management will be displayed here.</p>
    </div>
  `,
  styles: [`
    .leave-types { padding: 20px; }
  `]
})
export class LeaveTypesComponent {}
