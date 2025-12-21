import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { DropdownModule } from 'primeng/dropdown';
import { CalendarModule } from 'primeng/calendar';
import { InputTextModule } from 'primeng/inputtext';
import { FormsModule, ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { PerformanceService, Goal, ReviewCycle } from '../../../core/services/performance.service';
import { EmployeeService, Employee } from '../../../core/services/employee.service';

@Component({
  selector: 'app-goals',
  standalone: true,
  imports: [CommonModule, TableModule, ButtonModule, DialogModule, DropdownModule, CalendarModule, InputTextModule, FormsModule, ReactiveFormsModule],
  template: `
    <div class="goals">
      <div class="toolbar">
        <p-dropdown [options]="employees" optionLabel="fullName" optionValue="id" [(ngModel)]="filters.employeeId" placeholder="Employee" [style]="{width:'220px'}"></p-dropdown>
        <p-dropdown [options]="reviewCycles" optionLabel="name" optionValue="id" [(ngModel)]="filters.reviewCycleId" placeholder="Review Cycle" [style]="{width:'220px'}"></p-dropdown>
        <button pButton label="Filter" icon="pi pi-filter" (click)="load()"></button>
        <span class="spacer"></span>
        <button pButton label="New Goal" icon="pi pi-plus" (click)="openCreate()"></button>
      </div>

      <p-table [value]="goals" [paginator]="true" [rows]="10" [responsiveLayout]="'scroll'" [loading]="loading">
        <ng-template pTemplate="header">
          <tr>
            <th>Title</th>
            <th>Employee</th>
            <th>Cycle</th>
            <th>Due</th>
            <th>Status</th>
            <th>Priority</th>
          </tr>
        </ng-template>
        <ng-template pTemplate="body" let-g>
          <tr>
            <td>{{ g.title }}</td>
            <td>{{ g.employeeName }}</td>
            <td>{{ g.reviewCycleName }}</td>
            <td>{{ g.dueDate | date:'yyyy-MM-dd' }}</td>
            <td>{{ g.status }}</td>
            <td>{{ g.priority }}</td>
          </tr>
        </ng-template>
      </p-table>

      <p-dialog header="Create Goal" [(visible)]="createDialog" [modal]="true" [style]="{width:'600px'}">
        <form [formGroup]="form" class="form-grid">
          <div class="row">
            <label>Title</label>
            <input pInputText formControlName="title" />
          </div>
          <div class="row">
            <label>Description</label>
            <input pInputText formControlName="description" />
          </div>
          <div class="row">
            <label>Employee</label>
            <p-dropdown [options]="employees" optionLabel="fullName" optionValue="id" formControlName="employeeId"></p-dropdown>
          </div>
          <div class="row">
            <label>Review Cycle</label>
            <p-dropdown [options]="reviewCycles" optionLabel="name" optionValue="id" formControlName="reviewCycleId"></p-dropdown>
          </div>
          <div class="row">
            <label>Due Date</label>
            <p-calendar formControlName="dueDate" dateFormat="yy-mm-dd" [showIcon]="true"></p-calendar>
          </div>
          <div class="row">
            <label>Type</label>
            <p-dropdown [options]="goalTypeOptions" formControlName="goalType"></p-dropdown>
          </div>
          <div class="row">
            <label>Priority</label>
            <p-dropdown [options]="priorityOptions" formControlName="priority"></p-dropdown>
          </div>
        </form>
        <ng-template pTemplate="footer">
          <button pButton label="Cancel" class="p-button-text" (click)="createDialog=false"></button>
          <button pButton label="Create" (click)="create()" [disabled]="form.invalid || actionBusy"></button>
        </ng-template>
      </p-dialog>
    </div>
  `,
  styles: [`
    .goals { padding: 20px; }
    .toolbar { display: flex; gap: 12px; align-items: center; margin-bottom: 12px; }
    .spacer { flex: 1; }
    .form-grid { display: grid; gap: 12px; }
    .row { display: grid; gap: 6px; }
  `]
})
export class GoalsComponent {
  goals: Goal[] = [];
  employees: Employee[] = [];
  reviewCycles: ReviewCycle[] = [];
  loading = false;
  actionBusy = false;
  createDialog = false;

  filters: { employeeId?: number; reviewCycleId?: number } = {};

  goalTypeOptions = [
    { label: 'Performance', value: 'Performance' },
    { label: 'Development', value: 'Development' },
    { label: 'Project', value: 'Project' }
  ];
  priorityOptions = [
    { label: 'Low', value: 'Low' },
    { label: 'Medium', value: 'Medium' },
    { label: 'High', value: 'High' }
  ];

  form = this.fb.group({
    title: ['', Validators.required],
    description: ['', Validators.required],
    employeeId: [null as number | null, Validators.required],
    reviewCycleId: [null as number | null],
    dueDate: [null as Date | null, Validators.required],
    goalType: ['Performance', Validators.required],
    priority: ['Medium', Validators.required]
  });

  constructor(
    private perf: PerformanceService,
    private employeesSvc: EmployeeService,
    private fb: FormBuilder,
    private toastr: ToastrService
  ) {
    this.loadLookups();
    this.load();
  }

  loadLookups() {
    this.employeesSvc.getEmployees({ pageSize: 1000 }).subscribe({ next: (v) => (this.employees = v) });
    this.perf.getReviewCycles().subscribe({ next: (v) => (this.reviewCycles = v) });
  }

  load() {
    this.loading = true;
    this.perf.getGoals(this.filters).subscribe({
      next: (g) => { this.goals = g; this.loading = false; },
      error: () => { this.toastr.error('Failed to load goals'); this.loading = false; }
    });
  }

  openCreate() {
    this.form.reset({ goalType: 'Performance', priority: 'Medium' });
    this.createDialog = true;
  }

  create() {
    if (this.form.invalid) return;
    const v = this.form.value;
    this.actionBusy = true;
    this.perf.createGoal({
      title: v.title!,
      description: v.description!,
      employeeId: v.employeeId!,
      reviewCycleId: v.reviewCycleId ?? null,
      dueDate: this.toIso(v.dueDate!),
      goalType: v.goalType!,
      priority: v.priority!
    }).subscribe({
      next: () => { this.toastr.success('Goal created'); this.actionBusy = false; this.createDialog = false; this.load(); },
      error: () => { this.toastr.error('Failed to create goal'); this.actionBusy = false; }
    });
  }

  private toIso(d: Date): string {
    const pad = (n: number) => n.toString().padStart(2, '0');
    return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T00:00:00Z`;
  }
}
