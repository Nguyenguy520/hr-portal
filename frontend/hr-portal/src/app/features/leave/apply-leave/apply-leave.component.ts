import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators, FormGroup } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { DropdownModule } from 'primeng/dropdown';
import { CalendarModule } from 'primeng/calendar';
import { InputTextareaModule } from 'primeng/inputtextarea';
import { CheckboxModule } from 'primeng/checkbox';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { SkeletonModule } from 'primeng/skeleton';
import { LeaveService, LeaveType } from '../../../core/services/leave.service';

@Component({
  selector: 'app-apply-leave',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    DropdownModule,
    CalendarModule,
    InputTextareaModule,
    CheckboxModule,
    ButtonModule,
    CardModule,
    SkeletonModule
  ],
  template: `
    <div class="surface-ground min-h-screen p-3 md:p-4">
      <div class="mx-auto" style="max-width: 760px;">
        <p-card>
          <ng-template pTemplate="header">
            <div class="flex justify-content-between align-items-center p-2">
              <h2 class="m-0">Apply for Leave</h2>
            </div>
          </ng-template>

          <ng-container *ngIf="!loading(); else formSkeleton">
            <form [formGroup]="form" (ngSubmit)="onSubmit()" class="p-fluid">
              <div class="field">
                <label for="leaveType">Leave Type</label>
                <p-dropdown
                  inputId="leaveType"
                  [options]="leaveTypeOptions()"
                  optionLabel="name"
                  optionValue="id"
                  formControlName="leaveTypeId"
                  placeholder="Select a leave type"
                  class="w-full"
                ></p-dropdown>
                <small class="p-error" *ngIf="invalid('leaveTypeId')">Leave type is required</small>
              </div>

              <div class="grid">
                <div class="col-12 md:col-6">
                  <div class="field">
                    <label for="startDate">Start Date</label>
                    <p-calendar
                      inputId="startDate"
                      formControlName="startDate"
                      dateFormat="yy-mm-dd"
                      [showIcon]="true"
                      class="w-full"
                    ></p-calendar>
                    <small class="p-error" *ngIf="invalid('startDate')">Start date is required</small>
                  </div>
                </div>
                <div class="col-12 md:col-6">
                  <div class="field">
                    <label for="endDate">End Date</label>
                    <p-calendar
                      inputId="endDate"
                      formControlName="endDate"
                      dateFormat="yy-mm-dd"
                      [showIcon]="true"
                      class="w-full"
                    ></p-calendar>
                    <small class="p-error" *ngIf="invalid('endDate')">End date is required</small>
                  </div>
                </div>
              </div>

              <div class="field-checkbox">
                <p-checkbox formControlName="isHalfDay" [binary]="true" inputId="halfDay"></p-checkbox>
                <label for="halfDay" class="ml-2">Half day</label>
              </div>

              <div class="field" *ngIf="form.get('isHalfDay')?.value">
                <label for="halfDayPeriod">Half Day Period</label>
                <p-dropdown
                  inputId="halfDayPeriod"
                  formControlName="halfDayPeriod"
                  [options]="halfDayOptions"
                  placeholder="Select period"
                  class="w-full"
                ></p-dropdown>
              </div>

              <div class="field">
                <label for="reason">Reason</label>
                <textarea pInputTextarea rows="4" formControlName="reason" placeholder="Provide a reason"></textarea>
                <small class="p-error" *ngIf="invalid('reason')">Reason is required</small>
              </div>

              <div class="field">
                <p-button
                  type="submit"
                  label="Submit Request"
                  [loading]="submitting()"
                  [disabled]="form.invalid || submitting()"
                ></p-button>
              </div>
            </form>
          </ng-container>
          <ng-template #formSkeleton>
            <div class="p-3">
              <p-skeleton height="2.5rem" class="mb-3"></p-skeleton>
              <p-skeleton height="2.5rem" class="mb-3"></p-skeleton>
              <p-skeleton height="6rem" class="mb-3"></p-skeleton>
              <p-skeleton height="2.5rem" class="mb-3"></p-skeleton>
            </div>
          </ng-template>
        </p-card>
      </div>
    </div>
  `,
  styles: [`
    :host ::ng-deep .p-card { box-shadow: 0 10px 25px rgba(0,0,0,0.05); }
    .field { margin-bottom: 1rem; }
    textarea { width: 100%; }
  `]
})
export class ApplyLeaveComponent implements OnInit {
  form!: FormGroup;
  loading = signal(true);
  submitting = signal(false);
  leaveTypeOptions = signal<LeaveType[]>([]);
  halfDayOptions = [
    { label: 'Morning', value: 'Morning' },
    { label: 'Afternoon', value: 'Afternoon' }
  ];

  constructor(
    private fb: FormBuilder,
    private leaveService: LeaveService,
    private toastr: ToastrService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.form = this.fb.group({
      leaveTypeId: [null, Validators.required],
      startDate: [null, Validators.required],
      endDate: [null, Validators.required],
      reason: ['', [Validators.required, Validators.maxLength(1000)]],
      isHalfDay: [false],
      halfDayPeriod: [{ value: null, disabled: true }]
    });

    this.form.get('isHalfDay')!.valueChanges.subscribe((val: boolean) => {
      const ctrl = this.form.get('halfDayPeriod');
      if (val) ctrl?.enable(); else ctrl?.disable();
    });

    this.leaveService.getLeaveTypes().subscribe({
      next: (types) => this.leaveTypeOptions.set(types),
      error: () => this.toastr.error('Failed to load leave types'),
      complete: () => this.loading.set(false)
    });
  }

  invalid(name: string): boolean {
    const c = this.form.get(name);
    return !!c && c.invalid && (c.dirty || c.touched);
  }

  onSubmit(): void {
    if (this.form.invalid) return;
    const value = this.form.getRawValue();

    // Validate date order
    const start = value.startDate instanceof Date ? value.startDate : new Date(value.startDate);
    const end = value.endDate instanceof Date ? value.endDate : new Date(value.endDate);
    if (end < start) {
      this.toastr.error('End date must be on or after start date');
      return;
    }

    this.submitting.set(true);
    const payload = {
      leaveTypeId: value.leaveTypeId,
      startDate: start.toISOString(),
      endDate: end.toISOString(),
      reason: value.reason,
      isHalfDay: value.isHalfDay || false,
      halfDayPeriod: value.isHalfDay ? value.halfDayPeriod : undefined
    };

    this.leaveService.createLeaveRequest(payload).subscribe({
      next: (id) => {
        // Submit immediately after create
        this.leaveService.submitLeaveRequest(id).subscribe({
          next: () => {
            this.toastr.success('Leave request submitted');
            this.router.navigate(['/leave/requests']);
          },
          error: () => {
            this.toastr.warning('Request created but submit failed');
            this.router.navigate(['/leave/requests']);
          },
          complete: () => this.submitting.set(false)
        });
      },
      error: (e) => {
        this.toastr.error(e?.error?.message || 'Failed to create request');
        this.submitting.set(false);
      }
    });
  }
}
