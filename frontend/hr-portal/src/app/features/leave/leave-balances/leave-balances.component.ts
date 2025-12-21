import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-leave-balances',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="leave-balances">
      <h2>Leave Balances</h2>
      <p>Leave balances will be displayed here.</p>
    </div>
  `,
  styles: [`
    .leave-balances { padding: 20px; }
  `]
})
export class LeaveBalancesComponent {}
