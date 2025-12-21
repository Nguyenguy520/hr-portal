import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LeaveService } from '../../../core/services/leave.service';

@Component({
  selector: 'app-leave-balances',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="leave-balances">
      <h2>Leave Balances</h2>
      <div class="balances-grid">
        <div *ngFor="let balance of leaveBalances" class="balance-card">
          <h3>{{ balance.leaveTypeName }}</h3>
          <p>Allocated: {{ balance.allocatedDays }}</p>
          <p>Used: {{ balance.usedDays }}</p>
          <p>Remaining: {{ balance.remainingDays }}</p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .leave-balances { padding: 20px; }
    .balances-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(250px, 1fr)); gap: 20px; }
    .balance-card { padding: 15px; border: 1px solid #ddd; border-radius: 8px; }
  `]
})
export class LeaveBalancesComponent implements OnInit {
  leaveBalances: any[] = [];

  constructor(private leaveService: LeaveService) {}

  ngOnInit() {
    this.loadLeaveBalances();
  }

  loadLeaveBalances() {
    this.leaveService.getLeaveBalances().subscribe({
      next: (response) => {
        this.leaveBalances = response || [];
      },
      error: (error) => {
        console.error('Failed to load leave balances:', error);
      }
    });
  }
}
