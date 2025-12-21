import { Component, OnInit, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { TableModule } from 'primeng/table';
import { DropdownModule } from 'primeng/dropdown';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { CardModule } from 'primeng/card';
import { SkeletonModule } from 'primeng/skeleton';
import { ToastrService } from 'ngx-toastr';
import { LeaveService, LeaveRequest, LeaveType } from '../../../core/services/leave.service';

@Component({
  selector: 'app-leave-requests',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ReactiveFormsModule,
    TableModule,
    DropdownModule,
    InputTextModule,
    ButtonModule,
    TagModule,
    CardModule,
    SkeletonModule
  ],
  template: `
    <div class="surface-ground min-h-screen p-3 md:p-4">
      <p-card>
        <ng-template pTemplate="header">
          <div class="flex flex-column gap-3 p-2">
            <h2 class="m-0">Leave Requests</h2>
            <div class="grid">
              <div class="col-12 md:col-3">
                <p-dropdown
                  [options]="statusOptions"
                  [(ngModel)]="status"
                  placeholder="Filter by status"
                  class="w-full"
                  (onChange)="load()"
                ></p-dropdown>
              </div>
              <div class="col-12 md:col-3">
                <p-dropdown
                  [options]="leaveTypes()"
                  optionLabel="name"
                  optionValue="id"
                  [(ngModel)]="leaveTypeId"
                  placeholder="Filter by type"
                  class="w-full"
                  (onChange)="load()"
                ></p-dropdown>
              </div>
              <div class="col-12 md:col-3">
                <input pInputText type="text" [(ngModel)]="search" (keyup.enter)="load()" placeholder="Search by employee" class="w-full" />
              </div>
              <div class="col-12 md:col-3 text-right">
                <p-button label="Refresh" icon="pi pi-refresh" [text]="true" (click)="load()"></p-button>
              </div>
            </div>
          </div>
        </ng-template>

        <ng-container *ngIf="!loading(); else tableSkeleton">
          <p-table [value]="requests()" [paginator]="true" [rows]="10" [rowsPerPageOptions]="[10,20,50]" [responsiveLayout]="'stack'">
            <ng-template pTemplate="header">
              <tr>
                <th>Employee</th>
                <th>Type</th>
                <th>Dates</th>
                <th>Days</th>
                <th>Status</th>
                <th class="text-right">Actions</th>
              </tr>
            </ng-template>
            <ng-template pTemplate="body" let-r>
              <tr>
                <td>{{ r.employeeName }}</td>
                <td>{{ r.leaveTypeName }}</td>
                <td>{{ r.startDate | date:'shortDate' }} - {{ r.endDate | date:'shortDate' }}</td>
                <td>{{ r.daysRequested }}</td>
                <td><p-tag [value]="r.status" [severity]="getSeverity(r.status)"></p-tag></td>
                <td class="text-right">
                  <p-button icon="pi pi-check" severity="success" [text]="true" pTooltip="Approve" (click)="approve(r)" *ngIf="r.status==='Pending'"></p-button>
                  <p-button icon="pi pi-times" severity="danger" [text]="true" pTooltip="Reject" (click)="reject(r)" *ngIf="r.status==='Pending'"></p-button>
                </td>
              </tr>
            </ng-template>
          </p-table>
          <div class="p-4 text-600" *ngIf="!requests().length">No requests found.</div>
        </ng-container>
        <ng-template #tableSkeleton>
          <div class="p-3">
            <p-skeleton height="2rem" class="mb-2"></p-skeleton>
            <p-skeleton height="2rem" class="mb-2"></p-skeleton>
            <p-skeleton height="2rem" class="mb-2"></p-skeleton>
          </div>
        </ng-template>
      </p-card>
    </div>
  `,
  styles: [`
    :host ::ng-deep .p-card { box-shadow: 0 10px 25px rgba(0,0,0,0.05); }
  `]
})
export class LeaveRequestsComponent implements OnInit {
  loading = signal(true);
  requests = signal<LeaveRequest[]>([]);
  leaveTypes = signal<LeaveType[]>([]);

  // Filters
  status: string | null = 'Pending';
  leaveTypeId: number | null = null;
  search: string = '';

  statusOptions = [
    { label: 'All', value: null },
    { label: 'Pending', value: 'Pending' },
    { label: 'Approved', value: 'Approved' },
    { label: 'Rejected', value: 'Rejected' }
  ];

  constructor(private leaveService: LeaveService, private toastr: ToastrService) {}

  ngOnInit(): void {
    this.leaveService.getLeaveTypes().subscribe({
      next: (types) => this.leaveTypes.set(types)
    });
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.leaveService.getLeaveRequests({
      status: this.status || undefined,
      leaveTypeId: this.leaveTypeId || undefined,
      pageSize: 200
    }).subscribe({
      next: (list) => {
        const filtered = this.search
          ? list.filter(r => (r.employeeName || '').toLowerCase().includes(this.search.toLowerCase()))
          : list;
        this.requests.set(filtered);
      },
      error: () => this.toastr.error('Failed to load requests'),
      complete: () => this.loading.set(false)
    });
  }

  getSeverity(status: string): 'success' | 'secondary' | 'info' | 'warning' | 'danger' | 'contrast' | undefined {
    switch (status) {
      case 'Approved': return 'success';
      case 'Rejected': return 'danger';
      case 'Pending': return 'warning';
      default: return 'info';
    }
  }

  approve(r: LeaveRequest): void {
    this.leaveService.approveLeaveRequest(r.id).subscribe({
      next: () => { this.toastr.success('Approved'); this.load(); },
      error: () => this.toastr.error('Approve failed')
    });
  }

  reject(r: LeaveRequest): void {
    const reason = prompt('Rejection reason') || '';
    if (!reason.trim()) return;
    this.leaveService.rejectLeaveRequest(r.id, reason).subscribe({
      next: () => { this.toastr.success('Rejected'); this.load(); },
      error: () => this.toastr.error('Reject failed')
    });
  }
}
