import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';
import { ChartModule } from 'primeng/chart';
import { CalendarModule } from 'primeng/calendar';
import { SkeletonModule } from 'primeng/skeleton';

import { AuthService } from '../../core/services/auth.service';
import { LeaveService } from '../../core/services/leave.service';
import { EmployeeService } from '../../core/services/employee.service';
import { AttendanceService } from '../../core/services/attendance.service';
import { RecruitmentService } from '../../core/services/recruitment.service';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    CardModule,
    ButtonModule,
    TableModule,
    TagModule,
    ChartModule,
    CalendarModule,
    SkeletonModule
  ],
  template: `
    <div class="dashboard-container">
      <div class="grid">
        <!-- Welcome Card -->
        <div class="col-12">
          <p-card>
            <div class="flex justify-content-between align-items-center">
              <div>
                <h2 class="text-2xl font-bold text-900 mb-2">
                  Welcome back, {{ currentUser()?.firstName }}!
                </h2>
                <p class="text-600 m-0">Here's what's happening in your organization today.</p>
              </div>
              <div class="text-right">
                <p class="text-600 m-0">{{ currentDate | date:'fullDate' }}</p>
              </div>
            </div>
          </p-card>
        </div>

        <!-- Quick Stats -->
        <div class="col-12 md:col-3">
          <p-card styleClass="h-full">
            <div class="text-center">
              <i class="pi pi-users text-4xl text-blue-500 mb-3"></i>
              <h3 class="text-2xl font-bold text-900 mb-1">
                <ng-container *ngIf="!loadingStats(); else empSkeleton">{{ totalEmployees() }}</ng-container>
                <ng-template #empSkeleton><p-skeleton width="3rem" height="1.5rem"></p-skeleton></ng-template>
              </h3>
              <p class="text-600 m-0">Total Employees</p>
            </div>
          </p-card>
        </div>

        <div class="col-12 md:col-3">
          <p-card styleClass="h-full">
            <div class="text-center">
              <i class="pi pi-calendar text-4xl text-green-500 mb-3"></i>
              <h3 class="text-2xl font-bold text-900 mb-1">
                <ng-container *ngIf="!loadingStats(); else pendSkeleton">{{ pendingLeaves() }}</ng-container>
                <ng-template #pendSkeleton><p-skeleton width="3rem" height="1.5rem"></p-skeleton></ng-template>
              </h3>
              <p class="text-600 m-0">Pending Leaves</p>
            </div>
          </p-card>
        </div>

        <div class="col-12 md:col-3">
          <p-card styleClass="h-full">
            <div class="text-center">
              <i class="pi pi-clock text-4xl text-orange-500 mb-3"></i>
              <h3 class="text-2xl font-bold text-900 mb-1">
                <ng-container *ngIf="!loadingStats(); else attendSkeleton">{{ todayAttendance() }}%</ng-container>
                <ng-template #attendSkeleton><p-skeleton width="3rem" height="1.5rem"></p-skeleton></ng-template>
              </h3>
              <p class="text-600 m-0">Today's Attendance</p>
            </div>
          </p-card>
        </div>

        <div class="col-12 md:col-3">
          <p-card styleClass="h-full">
            <div class="text-center">
              <i class="pi pi-briefcase text-4xl text-purple-500 mb-3"></i>
              <h3 class="text-2xl font-bold text-900 mb-1">
                <ng-container *ngIf="!loadingStats(); else openPosSkeleton">{{ openPositions() }}</ng-container>
                <ng-template #openPosSkeleton><p-skeleton width="3rem" height="1.5rem"></p-skeleton></ng-template>
              </h3>
              <p class="text-600 m-0">Open Positions</p>
            </div>
          </p-card>
        </div>

        <!-- Recent Leave Requests (for managers/HR) -->
        <div class="col-12 md:col-8" *ngIf="canApproveLeaves()">
          <p-card>
            <ng-template pTemplate="header">
              <div class="flex justify-content-between align-items-center p-3">
                <h3 class="m-0">Recent Leave Requests</h3>
                <p-button 
                  label="View All" 
                  icon="pi pi-external-link" 
                  [text]="true"
                  routerLink="/leave/requests"
                ></p-button>
              </div>
            </ng-template>
            <ng-container *ngIf="!loadingRecent(); else recentSkeleton">
              <p-table [value]="recentLeaveRequests()" [paginator]="false" *ngIf="recentLeaveRequests().length; else noRecent">
                <ng-template pTemplate="header">
                  <tr>
                    <th>Employee</th>
                    <th>Leave Type</th>
                    <th>Dates</th>
                    <th>Days</th>
                    <th>Status</th>
                    <th>Actions</th>
                  </tr>
                </ng-template>
                <ng-template pTemplate="body" let-request>
                  <tr>
                    <td>{{ request.employeeName }}</td>
                    <td>{{ request.leaveTypeName }}</td>
                    <td>{{ request.startDate | date:'shortDate' }} - {{ request.endDate | date:'shortDate' }}</td>
                    <td>{{ request.daysRequested }}</td>
                    <td>
                      <p-tag 
                        [value]="request.status" 
                        [severity]="getStatusSeverity(request.status)"
                      ></p-tag>
                    </td>
                    <td>
                      <p-button 
                        icon="pi pi-check" 
                        [text]="true" 
                        severity="success"
                        pTooltip="Approve"
                        (click)="approveLeave(request.id)"
                        *ngIf="request.status === 'Pending'"
                      ></p-button>
                      <p-button 
                        icon="pi pi-times" 
                        [text]="true" 
                        severity="danger"
                        pTooltip="Reject"
                        (click)="rejectLeave(request.id)"
                        *ngIf="request.status === 'Pending'"
                      ></p-button>
                    </td>
                  </tr>
                </ng-template>
              </p-table>
              <ng-template #noRecent>
                <div class="p-4 text-600">No recent leave requests.</div>
              </ng-template>
            </ng-container>
            <ng-template #recentSkeleton>
              <div class="p-3">
                <p-skeleton height="2rem" class="mb-2"></p-skeleton>
                <p-skeleton height="2rem" class="mb-2"></p-skeleton>
                <p-skeleton height="2rem" class="mb-2"></p-skeleton>
              </div>
            </ng-template>
          </p-card>
        </div>

        <!-- My Leave Balance -->
        <div class="col-12 md:col-4">
          <p-card>
            <ng-template pTemplate="header">
              <div class="flex justify-content-between align-items-center p-3">
                <h3 class="m-0">My Leave Balance</h3>
                <p-button 
                  label="Apply Leave" 
                  icon="pi pi-plus" 
                  size="small"
                  routerLink="/leave/apply"
                ></p-button>
              </div>
            </ng-template>
            <ng-container *ngIf="!loadingBalances(); else balancesSkeleton">
              <div class="leave-balance-list" *ngIf="uniqueLeaveBalances().length; else noBalances">
                <div 
                  class="flex justify-content-between align-items-center py-2 border-bottom-1 surface-border"
                  *ngFor="let balance of uniqueLeaveBalances()"
                >
                  <div>
                    <span class="font-semibold">{{ balance.leaveTypeName }}</span>
                    <br>
                    <small class="text-600">{{ balance.usedDays }} used</small>
                  </div>
                  <div class="text-right">
                    <span class="text-lg font-bold text-primary">{{ balance.availableDays }}</span>
                    <br>
                    <small class="text-600">available</small>
                  </div>
                </div>
              </div>
              <ng-template #noBalances>
                <div class="p-3 text-600">No leave balances yet.</div>
              </ng-template>
            </ng-container>
            <ng-template #balancesSkeleton>
              <div class="p-3">
                <p-skeleton height="2rem" class="mb-2"></p-skeleton>
                <p-skeleton height="2rem" class="mb-2"></p-skeleton>
                <p-skeleton height="2rem" class="mb-2"></p-skeleton>
              </div>
            </ng-template>
          </p-card>
        </div>

        <!-- Quick Actions -->
        <div class="col-12">
          <p-card>
            <ng-template pTemplate="header">
              <h3 class="p-3 m-0">Quick Actions</h3>
            </ng-template>
            <div class="grid">
              <div class="col-12 md:col-2">
                <p-button 
                  label="Mark Attendance" 
                  icon="pi pi-clock"
                  styleClass="w-full"
                  routerLink="/attendance/mark"
                ></p-button>
              </div>
              <div class="col-12 md:col-2">
                <p-button 
                  label="Apply Leave" 
                  icon="pi pi-calendar"
                  styleClass="w-full"
                  routerLink="/leave/apply"
                ></p-button>
              </div>
              <div class="col-12 md:col-2">
                <p-button 
                  label="View Payslip" 
                  icon="pi pi-file-pdf"
                  styleClass="w-full"
                  routerLink="/payroll/payslips"
                ></p-button>
              </div>
              <div class="col-12 md:col-2" *ngIf="hasPermission('Employees.Read')">
                <p-button 
                  label="Employee Directory" 
                  icon="pi pi-users"
                  styleClass="w-full"
                  routerLink="/employees"
                ></p-button>
              </div>
              <div class="col-12 md:col-2" *ngIf="hasPermission('Recruitment.Manage')">
                <p-button 
                  label="Job Postings" 
                  icon="pi pi-briefcase"
                  styleClass="w-full"
                  routerLink="/recruitment/jobs"
                ></p-button>
              </div>
              <div class="col-12 md:col-2" *ngIf="hasRole('HR')">
                <p-button 
                  label="Reports" 
                  icon="pi pi-chart-bar"
                  styleClass="w-full"
                  routerLink="/reports"
                ></p-button>
              </div>
            </div>
          </p-card>
        </div>
      </div>
    </div>
  `
})
export class DashboardComponent implements OnInit {
  currentUser = this.authService.currentUser;
  currentDate = new Date();
  
  totalEmployees = signal(0);
  pendingLeaves = signal(0);
  todayAttendance = signal<number | null>(null);
  openPositions = signal<number | null>(null);
  recentLeaveRequests = signal<any[]>([]);
  myLeaveBalances = signal<any[]>([]);
  
  // Loading states
  loadingStats = signal(true);
  loadingRecent = signal(true);
  loadingBalances = signal(true);

  constructor(
    private authService: AuthService,
    private leaveService: LeaveService,
    private employeeService: EmployeeService,
    private attendanceService: AttendanceService,
    private recruitmentService: RecruitmentService,
    private toastr: ToastrService
  ) {}

  ngOnInit(): void {
    this.loadDashboardData();
  }

  private loadDashboardData(): void {
    // Load dashboard statistics
    this.loadStats();
    this.loadRecentLeaveRequests();
    this.loadMyLeaveBalances();
  }

  private loadStats(): void {
    // Employees count (approx via client-side count for now)
    this.employeeService.getEmployees({ pageSize: 1000 }).subscribe({
      next: (list) => this.totalEmployees.set(list.length),
      error: () => this.totalEmployees.set(0),
      complete: () => this.loadingStats.set(false)
    });

    // Pending leaves count for approvers
    if (this.canApproveLeaves()) {
      this.leaveService.getLeaveRequests({ status: 'Pending', pageSize: 100 }).subscribe({
        next: (list) => this.pendingLeaves.set(list.length),
        error: () => this.pendingLeaves.set(0),
        complete: () => this.loadingStats.set(false)
      });
    } else {
      this.pendingLeaves.set(0);
      this.loadingStats.set(false);
    }

    // Today's attendance
    this.attendanceService.getTodaySummary().subscribe({
      next: (s) => this.todayAttendance.set(Math.round((s.attendancePercentage ?? 0))),
      error: () => this.todayAttendance.set(null)
    });

    // Open positions (call only if user has permission)
    if (this.hasPermission('Recruitment.Manage')) {
      this.recruitmentService.getJobPostings({ status: 'Open' }).subscribe({
        next: (jobs) => this.openPositions.set(jobs.length),
        error: () => this.openPositions.set(null)
      });
    } else {
      this.openPositions.set(null);
    }
  }

  private loadRecentLeaveRequests(): void {
    if (this.canApproveLeaves()) {
      this.leaveService.getLeaveRequests({ status: 'Pending', pageSize: 5 }).subscribe({
        next: (list) => this.recentLeaveRequests.set(list),
        error: () => this.recentLeaveRequests.set([]),
        complete: () => this.loadingRecent.set(false)
      });
    } else {
      this.loadingRecent.set(false);
    }
  }

  private loadMyLeaveBalances(): void {
    // If API supports current user context, omit employeeId
    this.leaveService.getLeaveBalances().subscribe({
      next: (list) => this.myLeaveBalances.set(list),
      error: () => this.myLeaveBalances.set([]),
      complete: () => this.loadingBalances.set(false)
    });
  }

  canApproveLeaves(): boolean {
    return this.authService.hasPermission('Leaves.Approve');
  }

  hasRole(role: string): boolean {
    return this.authService.hasRole(role);
  }

  hasPermission(permission: string): boolean {
    return this.authService.hasPermission(permission);
  }

  getStatusSeverity(
    status: string
  ): 'success' | 'secondary' | 'info' | 'warning' | 'danger' | 'contrast' | undefined {
    switch (status) {
      case 'Approved': return 'success';
      case 'Rejected': return 'danger';
      case 'Pending': return 'warning';
      default: return 'info';
    }
  }

  approveLeave(id: number): void {
    this.leaveService.approveLeaveRequest(id).subscribe({
      next: () => {
        this.toastr.success('Leave approved');
        this.loadRecentLeaveRequests();
        this.loadStats();
      },
      error: () => this.toastr.error('Failed to approve leave')
    });
  }

  rejectLeave(id: number): void {
    const reason = prompt('Enter rejection reason:') || '';
    if (!reason.trim()) return;
    this.leaveService.rejectLeaveRequest(id, reason).subscribe({
      next: () => {
        this.toastr.success('Leave rejected');
        this.loadRecentLeaveRequests();
        this.loadStats();
      },
      error: () => this.toastr.error('Failed to reject leave')
    });
  }

  // Remove duplicate leave balances by leaveTypeName for cleaner UI
  uniqueLeaveBalances(): any[] {
    const seen = new Set<string>();
    const result: any[] = [];
    for (const b of this.myLeaveBalances()) {
      const key = `${b.leaveTypeName}`;
      if (!seen.has(key)) {
        seen.add(key);
        result.push(b);
      }
    }
    return result;
  }
}
