import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { EmployeeService, Employee } from '../../../core/services/employee.service';
import { TimesheetService } from '../../../core/services/timesheet.service';
import { ToastrService } from 'ngx-toastr';
import { DropdownModule } from 'primeng/dropdown';
import { CalendarModule } from 'primeng/calendar';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { ProgressSpinnerModule } from 'primeng/progressspinner';

@Component({
  selector: 'app-create-timesheet',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, DropdownModule, CalendarModule, ButtonModule, CardModule, ProgressSpinnerModule],
  template: `
    <div class="create-timesheet">
      <p-card header="Create Timesheet">
        <form [formGroup]="form" (ngSubmit)="onSubmit()" class="form-grid">
          <div class="form-row">
            <label>Employee</label>
            <p-dropdown
              [options]="employees"
              optionLabel="fullName"
              optionValue="id"
              formControlName="employeeId"
              [filter]="true"
              placeholder="Select employee">
            </p-dropdown>
          </div>

          <div class="form-row">
            <label>Week Start</label>
            <p-calendar formControlName="weekStartDate" dateFormat="yy-mm-dd" [showIcon]="true"></p-calendar>
          </div>

          <div class="form-row">
            <label>Week End</label>
            <p-calendar formControlName="weekEndDate" dateFormat="yy-mm-dd" [showIcon]="true"></p-calendar>
          </div>

          <div class="actions">
            <button pButton type="submit" label="Create" [disabled]="form.invalid || loading"></button>
          </div>
        </form>

        <div class="loading" *ngIf="loading">
          <p-progressSpinner></p-progressSpinner>
        </div>
      </p-card>
    </div>
  `,
  styles: [`
    .create-timesheet { padding: 20px; max-width: 700px; margin: 0 auto; }
    .form-grid { display: grid; gap: 16px; }
    .form-row { display: grid; gap: 8px; }
    .actions { display: flex; justify-content: flex-end; margin-top: 8px; }
  `]
})
export class CreateTimesheetComponent {
  form = this.fb.group({
    employeeId: [null as number | null, Validators.required],
    weekStartDate: [null as Date | null, Validators.required],
    weekEndDate: [null as Date | null, Validators.required]
  });

  employees: Employee[] = [];
  loading = false;

  constructor(
    private fb: FormBuilder,
    private employeeService: EmployeeService,
    private timesheetService: TimesheetService,
    private toastr: ToastrService
  ) {
    this.loadEmployees();
  }

  private loadEmployees() {
    this.employeeService.getEmployees({ pageSize: 1000 }).subscribe({
      next: (list) => (this.employees = list),
      error: () => this.toastr.error('Failed to load employees')
    });
  }

  onSubmit() {
    if (this.form.invalid) return;
    const v = this.form.value;
    // Ensure we send ISO dates
    const payload = {
      employeeId: v.employeeId!,
      weekStartDate: this.toIso(v.weekStartDate!),
      weekEndDate: this.toIso(v.weekEndDate!)
    };

    this.loading = true;
    this.timesheetService.createTimesheet(payload).subscribe({
      next: (id) => {
        this.loading = false;
        this.toastr.success('Timesheet created');
        this.form.reset();
      },
      error: () => {
        this.loading = false;
        this.toastr.error('Failed to create timesheet');
      }
    });
  }

  private toIso(d: Date): string {
    // Convert to yyyy-mm-dd for API; include time as midnight UTC
    const pad = (n: number) => n.toString().padStart(2, '0');
    return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T00:00:00Z`;
  }
}
