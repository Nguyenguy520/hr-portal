import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { DropdownModule } from 'primeng/dropdown';
import { CalendarModule } from 'primeng/calendar';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { TimesheetService, Timesheet } from '../../../core/services/timesheet.service';

@Component({
  selector: 'app-my-timesheets',
  standalone: true,
  imports: [CommonModule, TableModule, ButtonModule, DropdownModule, CalendarModule, FormsModule],
  template: `
    <div class="my-timesheets">
      <h2>My Timesheets</h2>

      <div class="toolbar">
        <p-dropdown [options]="statusOptions" [(ngModel)]="filters.status" placeholder="Status" [style]="{ width: '200px' }"></p-dropdown>
        <p-calendar [(ngModel)]="filters.fromDate" dateFormat="yy-mm-dd" [showIcon]="true" placeholder="From"></p-calendar>
        <p-calendar [(ngModel)]="filters.toDate" dateFormat="yy-mm-dd" [showIcon]="true" placeholder="To"></p-calendar>
        <button pButton label="Filter" icon="pi pi-filter" (click)="load()"></button>
        <span class="spacer"></span>
        <button pButton label="Refresh" icon="pi pi-refresh" (click)="load()"></button>
      </div>

      <p-table [value]="items" [loading]="loading" [paginator]="true" [rows]="10" [responsiveLayout]="'scroll'">
        <ng-template pTemplate="header">
          <tr>
            <th>Week</th>
            <th>Total Hours</th>
            <th>Status</th>
            <th>Submitted</th>
            <th>Approved</th>
            <th>Actions</th>
          </tr>
        </ng-template>
        <ng-template pTemplate="body" let-t>
          <tr>
            <td>{{ t.weekStartDate | date:'yyyy-MM-dd' }} - {{ t.weekEndDate | date:'yyyy-MM-dd' }}</td>
            <td>{{ t.totalHours }}</td>
            <td>{{ t.status }}</td>
            <td>{{ t.submittedDate ? (t.submittedDate | date:'short') : '-' }}</td>
            <td>{{ t.approvedDate ? (t.approvedDate | date:'short') : '-' }}</td>
            <td class="actions">
              <button pButton label="Submit" icon="pi pi-send" class="p-button-sm" (click)="submit(t)" [disabled]="actionBusy || !canSubmit(t)"></button>
            </td>
          </tr>
        </ng-template>
      </p-table>
    </div>
  `,
  styles: [`
    .my-timesheets { padding: 20px; }
    .toolbar { display: flex; gap: 12px; align-items: center; margin-bottom: 12px; }
    .spacer { flex: 1; }
    .actions { display: flex; gap: 8px; }
  `]
})
export class MyTimesheetsComponent {
  items: Timesheet[] = [];
  loading = false;
  actionBusy = false;

  filters: { status?: string; fromDate?: Date | null; toDate?: Date | null } = {};
  statusOptions = [
    { label: 'All', value: '' },
    { label: 'Draft', value: 'Draft' },
    { label: 'Submitted', value: 'Submitted' },
    { label: 'Approved', value: 'Approved' },
    { label: 'Rejected', value: 'Rejected' }
  ];

  constructor(private ts: TimesheetService, private toastr: ToastrService) {
    this.load();
  }

  private mapDate(d?: Date | null): string | undefined {
    if (!d) return undefined;
    const pad = (n: number) => n.toString().padStart(2, '0');
    return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
  }

  load() {
    this.loading = true;
    this.ts.getTimesheets({
      status: this.filters.status || undefined,
      fromDate: this.mapDate(this.filters.fromDate),
      toDate: this.mapDate(this.filters.toDate)
    }).subscribe({
      next: (list) => { this.items = list; this.loading = false; },
      error: () => { this.toastr.error('Failed to load timesheets'); this.loading = false; }
    });
  }

  canSubmit(t: Timesheet): boolean {
    return t.status === 'Draft' || t.status === 'Rejected';
  }

  submit(t: Timesheet) {
    if (!this.canSubmit(t)) return;
    this.actionBusy = true;
    this.ts.submitTimesheet(t.id).subscribe({
      next: () => { this.toastr.success('Timesheet submitted'); this.actionBusy = false; this.load(); },
      error: () => { this.toastr.error('Failed to submit timesheet'); this.actionBusy = false; }
    });
  }
}
