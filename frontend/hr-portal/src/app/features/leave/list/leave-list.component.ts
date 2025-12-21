import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { LeaveService } from '../../../core/services/leave.service';

@Component({
  selector: 'app-leave-list',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="leave-list">
      <h2>Leave Requests</h2>
      <div class="leave-grid">
        <div *ngFor="let leave of leaveRequests" class="leave-card">
          <h3>{{ leave.employeeName }}</h3>
          <p>{{ leave.leaveTypeName }}</p>
          <p>{{ leave.startDate | date }} - {{ leave.endDate | date }}</p>
          <span class="status">{{ leave.status }}</span>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .leave-list { padding: 20px; }
    .leave-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(300px, 1fr)); gap: 20px; }
    .leave-card { padding: 15px; border: 1px solid #ddd; border-radius: 8px; }
    .status { padding: 4px 8px; border-radius: 4px; font-size: 12px; }
  `]
})
export class LeaveListComponent implements OnInit {
  leaveRequests: any[] = [];

  constructor(private leaveService: LeaveService) {}

  ngOnInit() {
    this.loadLeaveRequests();
  }

  loadLeaveRequests() {
    this.leaveService.getLeaveRequests().subscribe({
      next: (response) => {
        this.leaveRequests = response || [];
      },
      error: (error) => {
        console.error('Failed to load leave requests:', error);
      }
    });
  }
}
