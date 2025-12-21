import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ToastrService } from 'ngx-toastr';
import { LeaveService } from '../../../core/services/leave.service';

@Component({
  selector: 'app-approve-leave',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="approve-leave">
      <h2>Pending Leave Approvals</h2>
      <div class="leave-grid">
        <div *ngFor="let leave of pendingLeaves" class="leave-card">
          <h3>{{ leave.employeeName }}</h3>
          <p>{{ leave.leaveTypeName }}</p>
          <p>{{ leave.startDate | date }} - {{ leave.endDate | date }}</p>
          <p>{{ leave.reason }}</p>
          <div class="actions">
            <button (click)="approveLeave(leave.id)" class="approve-btn">Approve</button>
            <button (click)="rejectLeave(leave.id)" class="reject-btn">Reject</button>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .approve-leave { padding: 20px; }
    .leave-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(350px, 1fr)); gap: 20px; }
    .leave-card { padding: 15px; border: 1px solid #ddd; border-radius: 8px; }
    .actions { margin-top: 10px; }
    .approve-btn { background: #28a745; color: white; padding: 8px 16px; border: none; border-radius: 4px; margin-right: 10px; }
    .reject-btn { background: #dc3545; color: white; padding: 8px 16px; border: none; border-radius: 4px; }
  `]
})
export class ApproveLeaveComponent implements OnInit {
  pendingLeaves: any[] = [];

  constructor(
    private leaveService: LeaveService,
    private toastr: ToastrService
  ) {}

  ngOnInit() {
    this.loadPendingLeaves();
  }

  loadPendingLeaves() {
    this.leaveService.getLeaveRequests({ status: 'Pending' }).subscribe({
      next: (response) => {
        this.pendingLeaves = response || [];
      },
      error: (error) => {
        console.error('Failed to load pending leaves:', error);
      }
    });
  }

  approveLeave(id: number) {
    this.leaveService.approveLeaveRequest(id, 'Approved').subscribe({
      next: () => {
        this.toastr.success('Leave request approved');
        this.loadPendingLeaves();
      },
      error: (error) => {
        this.toastr.error(error.message || 'Failed to approve leave');
      }
    });
  }

  rejectLeave(id: number) {
    this.leaveService.rejectLeaveRequest(id, 'Rejected').subscribe({
      next: () => {
        this.toastr.success('Leave request rejected');
        this.loadPendingLeaves();
      },
      error: (error) => {
        this.toastr.error(error.message || 'Failed to reject leave');
      }
    });
  }
}
