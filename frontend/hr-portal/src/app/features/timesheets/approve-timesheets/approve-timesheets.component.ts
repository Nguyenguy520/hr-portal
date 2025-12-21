import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { InputTextareaModule } from 'primeng/inputtextarea';
import { FormsModule } from '@angular/forms';
import { TimesheetService, Timesheet } from '../../../core/services/timesheet.service';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-approve-timesheets',
  standalone: true,
  imports: [CommonModule, TableModule, ButtonModule, DialogModule, InputTextareaModule, FormsModule],
  template: `
    <div class="approve-timesheets">
      <h2>Approve Timesheets</h2>
      <p-table [value]="timesheets" [loading]="loading" dataKey="id" [paginator]="true" [rows]="10" [responsiveLayout]="'scroll'">
        <ng-template pTemplate="header">
          <tr>
            <th>Employee</th>
            <th>Week</th>
            <th>Total Hours</th>
            <th>Status</th>
            <th>Actions</th>
          </tr>
        </ng-template>
        <ng-template pTemplate="body" let-t>
          <tr>
            <td>{{ t.employeeName }}</td>
            <td>{{ t.weekStartDate | date:'yyyy-MM-dd' }} - {{ t.weekEndDate | date:'yyyy-MM-dd' }}</td>
            <td>{{ t.totalHours }}</td>
            <td>{{ t.status }}</td>
            <td class="actions">
              <button pButton label="Approve" icon="pi pi-check" class="p-button-success p-button-sm" (click)="approve(t)" [disabled]="actionBusy"></button>
              <button pButton label="Reject" icon="pi pi-times" class="p-button-danger p-button-sm" (click)="openReject(t)" [disabled]="actionBusy"></button>
            </td>
          </tr>
        </ng-template>
      </p-table>

      <p-dialog header="Reject Timesheet" [(visible)]="rejectDialog" [modal]="true" [style]="{ width: '400px' }">
        <div class="dialog-body">
          <textarea pInputTextarea [(ngModel)]="rejectReason" rows="4" placeholder="Reason for rejection"></textarea>
        </div>
        <ng-template pTemplate="footer">
          <button pButton label="Cancel" class="p-button-text" (click)="rejectDialog=false"></button>
          <button pButton label="Reject" class="p-button-danger" (click)="confirmReject()" [disabled]="!rejectReason || actionBusy"></button>
        </ng-template>
      </p-dialog>
    </div>
  `,
  styles: [`
    .approve-timesheets { padding: 20px; }
    .actions { display: flex; gap: 8px; }
    .dialog-body { padding: 8px 0; }
  `]
})
export class ApproveTimesheetsComponent {
  timesheets: Timesheet[] = [];
  loading = false;
  actionBusy = false;
  rejectDialog = false;
  rejectReason = '';
  selected?: Timesheet;

  constructor(private tsService: TimesheetService, private toastr: ToastrService) {
    this.load();
  }

  load() {
    this.loading = true;
    this.tsService.getTimesheets({ status: 'Submitted' }).subscribe({
      next: (res) => { this.timesheets = res; this.loading = false; },
      error: () => { this.toastr.error('Failed to load timesheets'); this.loading = false; }
    });
  }

  approve(t: Timesheet) {
    this.actionBusy = true;
    this.tsService.approveTimesheet(t.id).subscribe({
      next: () => { this.toastr.success('Timesheet approved'); this.actionBusy = false; this.load(); },
      error: () => { this.toastr.error('Approval failed'); this.actionBusy = false; }
    });
  }

  openReject(t: Timesheet) {
    this.selected = t;
    this.rejectReason = '';
    this.rejectDialog = true;
  }

  confirmReject() {
    if (!this.selected) return;
    this.actionBusy = true;
    this.tsService.rejectTimesheet(this.selected.id, this.rejectReason).subscribe({
      next: () => { this.toastr.success('Timesheet rejected'); this.actionBusy = false; this.rejectDialog = false; this.load(); },
      error: () => { this.toastr.error('Rejection failed'); this.actionBusy = false; }
    });
  }
}
