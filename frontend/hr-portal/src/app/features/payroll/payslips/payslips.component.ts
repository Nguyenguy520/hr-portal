import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TableModule } from 'primeng/table';
import { DropdownModule } from 'primeng/dropdown';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { TagModule } from 'primeng/tag';
import { SkeletonModule } from 'primeng/skeleton';
import { ToastrService } from 'ngx-toastr';
import { PayrollService, Payslip, PayRun } from '../../../core/services/payroll.service';

@Component({
  selector: 'app-payslips',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    TableModule,
    DropdownModule,
    InputTextModule,
    ButtonModule,
    CardModule,
    TagModule,
    SkeletonModule
  ],
  template: `
    <div class="surface-ground min-h-screen p-3 md:p-4">
      <p-card>
        <ng-template pTemplate="header">
          <div class="grid align-items-center">
            <div class="col-12 md:col-3">
              <p-dropdown [options]="payRuns()" optionLabel="payRunNumber" optionValue="id" [(ngModel)]="payRunId" placeholder="Filter by pay run" class="w-full" (onChange)="load()"></p-dropdown>
            </div>
            <div class="col-12 md:col-3">
              <input pInputText [(ngModel)]="search" (keyup.enter)="load()" placeholder="Search by employee" class="w-full"/>
            </div>
            <div class="col-12 md:col-3">
              <p-button label="Refresh" icon="pi pi-refresh" [text]="true" (click)="load()"></p-button>
            </div>
          </div>
        </ng-template>

        <ng-container *ngIf="!loading(); else tableSkeleton">
          <p-table [value]="filteredPayslips()" [paginator]="true" [rows]="10" [rowsPerPageOptions]="[10,20,50]">
            <ng-template pTemplate="header">
              <tr>
                <th>#</th>
                <th>Employee</th>
                <th>Pay Run</th>
                <th>Gross</th>
                <th>Deductions</th>
                <th>Net</th>
                <th>Date</th>
                <th class="text-right">Actions</th>
              </tr>
            </ng-template>
            <ng-template pTemplate="body" let-p let-rowIndex="rowIndex">
              <tr>
                <td>{{ rowIndex + 1 }}</td>
                <td>{{ p.employeeName }} ({{ p.employeeNumber }})</td>
                <td>{{ p.payRunNumber }}</td>
                <td>{{ p.grossPay | number:'1.0-0' }}</td>
                <td>{{ (p.taxDeduction + p.socialSecurityDeduction + p.otherDeductions) | number:'1.0-0' }}</td>
                <td><b>{{ p.netPay | number:'1.0-0' }}</b></td>
                <td>{{ p.payDate | date:'mediumDate' }}</td>
                <td class="text-right">
                  <p-button icon="pi pi-download" [text]="true" pTooltip="Download PDF" (click)="downloadPdf(p.id)"></p-button>
                </td>
              </tr>
            </ng-template>
          </p-table>
          <div class="p-4 text-600" *ngIf="!filteredPayslips().length">No payslips found.</div>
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
  `
})
export class PayslipsComponent implements OnInit {
  loading = signal(true);
  payslips = signal<Payslip[]>([]);
  payRuns = signal<PayRun[]>([] as any);
  payRunId: number | null = null;
  search = '';

  constructor(private payroll: PayrollService, private toastr: ToastrService) {}

  ngOnInit(): void {
    this.loadPayRuns();
    this.load();
  }

  loadPayRuns(): void {
    this.payroll.getPayRuns().subscribe({
      next: (runs) => this.payRuns.set(runs),
      error: () => {}
    });
  }

  load(): void {
    this.loading.set(true);
    this.payroll.getPayslips({ payRunId: this.payRunId || undefined }).subscribe({
      next: (list) => this.payslips.set(list),
      error: () => { this.toastr.error('Failed to load payslips'); this.payslips.set([]); },
      complete: () => this.loading.set(false)
    });
  }

  filteredPayslips(): Payslip[] {
    const s = this.search.trim().toLowerCase();
    if (!s) return this.payslips();
    return this.payslips().filter(p => (p.employeeName || '').toLowerCase().includes(s) || (p.employeeNumber || '').toLowerCase().includes(s));
  }

  downloadPdf(id: number): void {
    this.payroll.downloadPayslipPdf(id).subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `payslip-${id}.pdf`;
        a.click();
        window.URL.revokeObjectURL(url);
      },
      error: () => this.toastr.error('Failed to download PDF')
    });
  }
}
