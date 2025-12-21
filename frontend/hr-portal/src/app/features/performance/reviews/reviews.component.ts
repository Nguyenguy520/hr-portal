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
import { PerformanceService, PerformanceReview, ReviewCycle } from '../../../core/services/performance.service';
import { EmployeeService, Employee } from '../../../core/services/employee.service';

@Component({
  selector: 'app-reviews',
  standalone: true,
  imports: [CommonModule, TableModule, ButtonModule, DialogModule, DropdownModule, CalendarModule, InputTextModule, FormsModule, ReactiveFormsModule],
  template: `
    <div class="reviews">
      <div class="toolbar">
        <p-dropdown [options]="employees" optionLabel="fullName" optionValue="id" [(ngModel)]="filters.employeeId" placeholder="Employee" [style]="{width:'220px'}"></p-dropdown>
        <p-dropdown [options]="reviewCycles" optionLabel="name" optionValue="id" [(ngModel)]="filters.reviewCycleId" placeholder="Review Cycle" [style]="{width:'220px'}"></p-dropdown>
        <p-dropdown [options]="yearOptions" [(ngModel)]="filters.year" placeholder="Year" [style]="{width:'140px'}"></p-dropdown>
        <button pButton label="Filter" icon="pi pi-filter" (click)="load()"></button>
        <span class="spacer"></span>
        <button pButton label="New Review" icon="pi pi-plus" (click)="openCreate()"></button>
      </div>

      <p-table [value]="reviews" [paginator]="true" [rows]="10" [responsiveLayout]="'scroll'" [loading]="loading">
        <ng-template pTemplate="header">
          <tr>
            <th>Employee</th>
            <th>Cycle</th>
            <th>Review Date</th>
            <th>Rating</th>
            <th>Actions</th>
          </tr>
        </ng-template>
        <ng-template pTemplate="body" let-r>
          <tr>
            <td>{{ r.employeeName }}</td>
            <td>{{ r.reviewCycleName }}</td>
            <td>{{ r.reviewDate | date:'yyyy-MM-dd' }}</td>
            <td>{{ r.overallRating }}</td>
            <td class="actions">
              <button pButton label="Submit" icon="pi pi-send" class="p-button-sm" (click)="openSubmit(r)"></button>
            </td>
          </tr>
        </ng-template>
      </p-table>

      <p-dialog header="Create Review" [(visible)]="createDialog" [modal]="true" [style]="{width:'600px'}">
        <form [formGroup]="createForm" class="form-grid">
          <div class="row"><label>Employee</label>
            <p-dropdown [options]="employees" optionLabel="fullName" optionValue="id" formControlName="employeeId"></p-dropdown>
          </div>
          <div class="row"><label>Review Cycle</label>
            <p-dropdown [options]="reviewCycles" optionLabel="name" optionValue="id" formControlName="reviewCycleId"></p-dropdown>
          </div>
          <div class="row"><label>Review Date</label>
            <p-calendar formControlName="reviewDate" dateFormat="yy-mm-dd" [showIcon]="true"></p-calendar>
          </div>
          <div class="row"><label>Rating</label>
            <input pInputText type="number" min="1" max="5" formControlName="overallRating" />
          </div>
          <div class="row"><label>Comments</label>
            <input pInputText formControlName="comments" />
          </div>
          <div class="row"><label>Goals</label>
            <input pInputText formControlName="goals" />
          </div>
          <div class="row"><label>Achievements</label>
            <input pInputText formControlName="achievements" />
          </div>
        </form>
        <ng-template pTemplate="footer">
          <button pButton label="Cancel" class="p-button-text" (click)="createDialog=false"></button>
          <button pButton label="Create" (click)="create()" [disabled]="createForm.invalid || actionBusy"></button>
        </ng-template>
      </p-dialog>

      <p-dialog header="Submit Review" [(visible)]="submitDialog" [modal]="true" [style]="{width:'500px'}">
        <form [formGroup]="submitForm" class="form-grid">
          <div class="row"><label>Comments</label>
            <input pInputText formControlName="comments" />
          </div>
          <div class="row"><label>Rating</label>
            <input pInputText type="number" min="1" max="5" formControlName="overallRating" />
          </div>
        </form>
        <ng-template pTemplate="footer">
          <button pButton label="Cancel" class="p-button-text" (click)="submitDialog=false"></button>
          <button pButton label="Submit" (click)="submit()" [disabled]="submitForm.invalid || actionBusy"></button>
        </ng-template>
      </p-dialog>
    </div>
  `,
  styles: [`
    .reviews { padding: 20px; }
    .toolbar { display: flex; gap: 12px; align-items: center; margin-bottom: 12px; }
    .spacer { flex: 1; }
    .actions { display: flex; gap: 8px; }
    .form-grid { display: grid; gap: 12px; }
    .row { display: grid; gap: 6px; }
  `]
})
export class ReviewsComponent {
  reviews: PerformanceReview[] = [];
  employees: Employee[] = [];
  reviewCycles: ReviewCycle[] = [];
  yearOptions = this.buildYearOptions();
  loading = false;
  actionBusy = false;

  filters: { employeeId?: number; reviewCycleId?: number; year?: number } = {};

  createDialog = false;
  submitDialog = false;
  selected?: PerformanceReview;

  createForm = this.fb.group({
    employeeId: [null as number | null, Validators.required],
    reviewCycleId: [null as number | null, Validators.required],
    reviewDate: [new Date(), Validators.required],
    overallRating: [3, [Validators.required, Validators.min(1), Validators.max(5)]],
    comments: [''],
    goals: [''],
    achievements: ['']
  });

  submitForm = this.fb.group({
    comments: [''],
    overallRating: [3, [Validators.required, Validators.min(1), Validators.max(5)]]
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

  buildYearOptions() {
    const now = new Date().getFullYear();
    return Array.from({ length: 6 }, (_, i) => ({ label: `${now - i}`, value: now - i }));
  }

  loadLookups() {
    this.employeesSvc.getEmployees({ pageSize: 1000 }).subscribe({ next: (v) => (this.employees = v) });
    this.perf.getReviewCycles().subscribe({ next: (v) => (this.reviewCycles = v) });
  }

  load() {
    this.loading = true;
    this.perf.getPerformanceReviews(this.filters).subscribe({
      next: (list) => { this.reviews = list; this.loading = false; },
      error: () => { this.toastr.error('Failed to load reviews'); this.loading = false; }
    });
  }

  openCreate() {
    this.createForm.reset({ reviewDate: new Date(), overallRating: 3 });
    this.createDialog = true;
  }

  create() {
    if (this.createForm.invalid) return;
    const v = this.createForm.value;
    this.actionBusy = true;
    this.perf.createPerformanceReview({
      employeeId: v.employeeId!,
      reviewCycleId: v.reviewCycleId!,
      reviewDate: this.toIso(v.reviewDate!),
      overallRating: v.overallRating!,
      comments: v.comments || '',
      goals: v.goals || '',
      achievements: v.achievements || ''
    }).subscribe({
      next: () => { this.toastr.success('Review created'); this.actionBusy = false; this.createDialog = false; this.load(); },
      error: () => { this.toastr.error('Failed to create review'); this.actionBusy = false; }
    });
  }

  openSubmit(r: PerformanceReview) {
    this.selected = r;
    this.submitForm.reset({ comments: r.comments, overallRating: r.overallRating });
    this.submitDialog = true;
  }

  submit() {
    if (!this.selected || this.submitForm.invalid) return;
    const v = this.submitForm.value;
    this.actionBusy = true;
    this.perf.submitPerformanceReview(this.selected.id, { comments: v.comments || '', overallRating: v.overallRating! }).subscribe({
      next: () => { this.toastr.success('Review submitted'); this.actionBusy = false; this.submitDialog = false; this.load(); },
      error: () => { this.toastr.error('Failed to submit review'); this.actionBusy = false; }
    });
  }

  private toIso(d: Date): string {
    const pad = (n: number) => n.toString().padStart(2, '0');
    return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T00:00:00Z`;
  }
}
