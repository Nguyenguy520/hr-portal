import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { DialogModule } from 'primeng/dialog';
import { DropdownModule } from 'primeng/dropdown';
import { CalendarModule } from 'primeng/calendar';
import { FormsModule, ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { PayrollService, PayrollCalendar, PayRun } from '../../../core/services/payroll.service';

@Component({
  selector: 'app-run-payroll',
  standalone: true,
  imports: [CommonModule, TableModule, ButtonModule, DialogModule, DropdownModule, CalendarModule, FormsModule, ReactiveFormsModule],
  template: `
    <div class="run-payroll">
      <div class="toolbar">
        <p-dropdown [options]="calendars" optionLabel="name" optionValue="id" [(ngModel)]="filters.payrollCalendarId" placeholder="Calendar" [style]="{width:'240px'}"></p-dropdown>
        <p-dropdown [options]="yearOptions" [(ngModel)]="filters.year" placeholder="Year" [style]="{width:'140px'}"></p-dropdown>
        <button pButton label="Filter" icon="pi pi-filter" (click)="load()"></button>
        <span class="spacer"></span>
        <button pButton label="New Pay Run" icon="pi pi-plus" (click)="openCreate()"></button>
      </div>

      <p-table [value]="payRuns" [loading]="loading" [paginator]="true" [rows]="10" [responsiveLayout]="'scroll'">
        <ng-template pTemplate="header">
          <tr>
            <th>Run #</th>
            <th>Calendar</th>
            <th>Period</th>
            <th>Pay Date</th>
            <th>Status</th>
            <th>Employees</th>
            <th>Net Pay</th>
            <th>Actions</th>
          </tr>
        </ng-template>
        <ng-template pTemplate="body" let-r>
          <tr>
            <td>{{ r.payRunNumber }}</td>
            <td>{{ r.payrollCalendarName }}</td>
            <td>{{ r.payPeriodStart | date:'yyyy-MM-dd' }} - {{ r.payPeriodEnd | date:'yyyy-MM-dd' }}</td>
            <td>{{ r.payDate | date:'yyyy-MM-dd' }}</td>
            <td>{{ r.status }}</td>
            <td>{{ r.employeeCount }}</td>
            <td>{{ r.totalNetPay | number:'1.2-2' }}</td>
            <td class="actions">
              <button pButton label="Process" class="p-button-sm" icon="pi pi-cog" (click)="process(r)" [disabled]="actionBusy"></button>
              <button pButton label="Approve" class="p-button-success p-button-sm" icon="pi pi-check" (click)="approve(r)" [disabled]="actionBusy"></button>
            </td>
          </tr>
        </ng-template>
      </p-table>

      <p-dialog header="Create Pay Run" [(visible)]="createDialog" [modal]="true" [style]="{width:'600px'}">
        <form [formGroup]="form" class="form-grid">
          <div class="row"><label>Calendar</label>
            <p-dropdown [options]="calendars" optionLabel="name" optionValue="id" formControlName="payrollCalendarId"></p-dropdown>
          </div>
          <div class="row"><label>Period Start</label>
            <p-calendar formControlName="payPeriodStart" dateFormat="yy-mm-dd" [showIcon]="true"></p-calendar>
          </div>
          <div class="row"><label>Period End</label>
            <p-calendar formControlName="payPeriodEnd" dateFormat="yy-mm-dd" [showIcon]="true"></p-calendar>
          </div>
          <div class="row"><label>Pay Date</label>
            <p-calendar formControlName="payDate" dateFormat="yy-mm-dd" [showIcon]="true"></p-calendar>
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
    .run-payroll { padding: 20px; }
    .toolbar { display: flex; gap: 12px; align-items: center; margin-bottom: 12px; }
    .spacer { flex: 1; }
    .actions { display: flex; gap: 8px; }
    .form-grid { display: grid; gap: 12px; }
    .row { display: grid; gap: 6px; }
  `]
})
export class RunPayrollComponent {
  calendars: PayrollCalendar[] = [];
  payRuns: PayRun[] = [];
  loading = false;
  actionBusy = false;
  createDialog = false;

  filters: { payrollCalendarId?: number; year?: number } = {};
  yearOptions = this.buildYearOptions();

  form = this.fb.group({
    payrollCalendarId: [null as number | null, Validators.required],
    payPeriodStart: [new Date(), Validators.required],
    payPeriodEnd: [new Date(), Validators.required],
    payDate: [new Date(), Validators.required]
  });

  constructor(private payroll: PayrollService, private fb: FormBuilder, private toastr: ToastrService) {
    this.loadCalendars();
    this.load();
  }

  buildYearOptions() {
    const now = new Date().getFullYear();
    return Array.from({ length: 6 }, (_, i) => ({ label: `${now - i}`, value: now - i }));
  }

  loadCalendars() {
    this.payroll.getPayrollCalendars().subscribe({ next: (cal) => (this.calendars = cal) });
  }

  load() {
    this.loading = true;
    this.payroll.getPayRuns(this.filters).subscribe({
      next: (list) => { this.payRuns = list; this.loading = false; },
      error: () => { this.toastr.error('Failed to load pay runs'); this.loading = false; }
    });
  }

  openCreate() {
    this.form.reset({ payPeriodStart: new Date(), payPeriodEnd: new Date(), payDate: new Date() });
    this.createDialog = true;
  }

  create() {
    if (this.form.invalid) return;
    const v = this.form.value;
    this.actionBusy = true;
    this.payroll.createPayRun({
      payrollCalendarId: v.payrollCalendarId!,
      payPeriodStart: this.toIso(v.payPeriodStart!),
      payPeriodEnd: this.toIso(v.payPeriodEnd!),
      payDate: this.toIso(v.payDate!)
    }).subscribe({
      next: () => { this.toastr.success('Pay run created'); this.actionBusy = false; this.createDialog = false; this.load(); },
      error: () => { this.toastr.error('Failed to create pay run'); this.actionBusy = false; }
    });
  }

  process(r: PayRun) {
    this.actionBusy = true;
    this.payroll.processPayRun(r.id).subscribe({
      next: () => { this.toastr.success('Pay run processed'); this.actionBusy = false; this.load(); },
      error: () => { this.toastr.error('Process failed'); this.actionBusy = false; }
    });
  }

  approve(r: PayRun) {
    this.actionBusy = true;
    this.payroll.approvePayRun(r.id).subscribe({
      next: () => { this.toastr.success('Pay run approved'); this.actionBusy = false; this.load(); },
      error: () => { this.toastr.error('Approve failed'); this.actionBusy = false; }
    });
  }

  private toIso(d: Date): string {
    const pad = (n: number) => n.toString().padStart(2, '0');
    return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T00:00:00Z`;
  }
}
