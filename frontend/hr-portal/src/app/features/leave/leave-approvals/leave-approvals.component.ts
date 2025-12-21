import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-leave-approvals',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="leave-approvals">
      <h2>Leave Approvals</h2>
      <p>Leave approval management will be displayed here.</p>
    </div>
  `,
  styles: [`
    .leave-approvals { padding: 20px; }
  `]
})
export class LeaveApprovalsComponent {}
