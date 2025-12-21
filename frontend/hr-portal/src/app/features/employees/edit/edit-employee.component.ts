import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { EmployeeService } from '../../../core/services/employee.service';

@Component({
  selector: 'app-edit-employee',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div class="edit-employee">
      <h2>Edit Employee</h2>
      <form [formGroup]="employeeForm" (ngSubmit)="onSubmit()" *ngIf="employee">
        <div class="form-group">
          <input type="text" formControlName="firstName" placeholder="First Name" />
        </div>
        <div class="form-group">
          <input type="text" formControlName="lastName" placeholder="Last Name" />
        </div>
        <div class="form-group">
          <input type="email" formControlName="email" placeholder="Email" />
        </div>
        <div class="form-group">
          <input type="text" formControlName="phoneNumber" placeholder="Phone Number" />
        </div>
        <button type="submit" [disabled]="!employeeForm.valid || isLoading">
          {{ isLoading ? 'Updating...' : 'Update Employee' }}
        </button>
      </form>
    </div>
  `,
  styles: [`
    .edit-employee { padding: 20px; max-width: 600px; margin: 0 auto; }
    .form-group { margin-bottom: 15px; }
    input { width: 100%; padding: 10px; border: 1px solid #ddd; border-radius: 4px; }
    button { padding: 10px 20px; background: #007bff; color: white; border: none; border-radius: 4px; }
  `]
})
export class EditEmployeeComponent implements OnInit {
  employeeForm: FormGroup;
  isLoading = false;
  employee: any = null;
  employeeId: number = 0;

  constructor(
    private fb: FormBuilder,
    private employeeService: EmployeeService,
    private route: ActivatedRoute,
    private router: Router,
    private toastr: ToastrService
  ) {
    this.employeeForm = this.fb.group({
      firstName: ['', [Validators.required]],
      lastName: ['', [Validators.required]],
      email: ['', [Validators.required, Validators.email]],
      phoneNumber: ['', [Validators.required]]
    });
  }

  ngOnInit() {
    this.employeeId = +this.route.snapshot.params['id'];
    this.loadEmployee();
  }

  loadEmployee() {
    this.employeeService.getEmployee(this.employeeId).subscribe({
      next: (response) => {
        this.employee = response;
        this.employeeForm.patchValue(this.employee);
      },
      error: (error) => {
        this.toastr.error('Failed to load employee');
        this.router.navigate(['/employees']);
      }
    });
  }

  onSubmit() {
    if (this.employeeForm.valid) {
      this.isLoading = true;
      const updateData = { ...this.employeeForm.value, id: this.employeeId };
      
      this.employeeService.updateEmployee(this.employeeId, updateData).subscribe({
        next: () => {
          this.toastr.success('Employee updated successfully');
          this.router.navigate(['/employees']);
        },
        error: (error) => {
          this.toastr.error(error.message || 'Failed to update employee');
          this.isLoading = false;
        }
      });
    }
  }
}
