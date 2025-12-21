import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TableModule } from 'primeng/table';
import { InputTextModule } from 'primeng/inputtext';
import { DropdownModule } from 'primeng/dropdown';
import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { TagModule } from 'primeng/tag';
import { SkeletonModule } from 'primeng/skeleton';
import { ToastrService } from 'ngx-toastr';
import { EmployeeService, Employee } from '../../../core/services/employee.service';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [CommonModule, FormsModule, TableModule, InputTextModule, DropdownModule, ButtonModule, CardModule, TagModule, SkeletonModule],
  template: `
    <div class="surface-ground min-h-screen p-3 md:p-4">
      <p-card>
        <ng-template pTemplate="header">
          <div class="grid align-items-center">
            <div class="col-12 md:col-3">
              <input pInputText [(ngModel)]="search" (keyup.enter)="load()" placeholder="Search by name, email or number" class="w-full" />
            </div>
            <div class="col-12 md:col-3">
              <p-dropdown [options]="statusOptions" [(ngModel)]="status" placeholder="Filter by status" class="w-full" (onChange)="load()"></p-dropdown>
            </div>
            <div class="col-12 md:col-3">
              <p-button label="Refresh" icon="pi pi-refresh" [text]="true" (click)="load()"></p-button>
            </div>
          </div>
        </ng-template>

        <ng-container *ngIf="!loading(); else tableSkeleton">
          <p-table [value]="employees()" [paginator]="true" [rows]="10" [rowsPerPageOptions]="[10,20,50]">
            <ng-template pTemplate="header">
              <tr>
                <th>#</th>
                <th>Name</th>
                <th>Employee #</th>
                <th>Department</th>
                <th>Job Title</th>
                <th>Status</th>
              </tr>
            </ng-template>
            <ng-template pTemplate="body" let-e let-rowIndex="rowIndex">
              <tr>
                <td>{{ rowIndex + 1 }}</td>
                <td>{{ e.fullName }}</td>
                <td>{{ e.employeeNumber }}</td>
                <td>{{ e.departmentName }}</td>
                <td>{{ e.jobTitleName }}</td>
                <td>
                  <p-tag [value]="e.status" [severity]="e.status === 'Active' ? 'success' : 'secondary'"></p-tag>
                </td>
              </tr>
            </ng-template>
          </p-table>
          <div class="p-4 text-600" *ngIf="!employees().length">No employees found.</div>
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
    :host ::ng-deep .p-card { box-shadow: 0 10px 25px rgba(0,0,0,.06); }
  `]
})
export class EmployeeListComponent implements OnInit {
  loading = signal(true);
  employees = signal<Employee[]>([]);
  search = '';
  status: string | null = null;
  statusOptions = [
    { label: 'All', value: null },
    { label: 'Active', value: 'Active' },
    { label: 'Inactive', value: 'Inactive' }
  ];

  constructor(private empService: EmployeeService, private toastr: ToastrService) {}

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.empService.getEmployees({ searchTerm: this.search || undefined, status: this.status || undefined, pageSize: 200 }).subscribe({
      next: (list) => this.employees.set(list),
      error: () => { this.toastr.error('Failed to load employees'); this.employees.set([]); },
      complete: () => this.loading.set(false)
    });
  }
}
