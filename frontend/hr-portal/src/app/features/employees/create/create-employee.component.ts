import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { EmployeeService } from '../../../core/services/employee.service';

@Component({
  selector: 'app-create-employee',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div class="create-employee">
      <h2>Create Employee</h2>
      <form [formGroup]="employeeForm" (ngSubmit)="onSubmit()">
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
          {{ isLoading ? 'Creating...' : 'Create Employee' }}
        </button>
      </form>
    </div>
  `,
  styles: [`
    .create-employee { padding: 20px; max-width: 600px; margin: 0 auto; }
    .form-group { margin-bottom: 15px; }
    input { width: 100%; padding: 10px; border: 1px solid #ddd; border-radius: 4px; }
    button { padding: 10px 20px; background: #007bff; color: white; border: none; border-radius: 4px; }
  `]
})
export class CreateEmployeeComponent {
  employeeForm: FormGroup;
  isLoading = false;

  constructor(
    private fb: FormBuilder,
    private employeeService: EmployeeService,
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

  onSubmit() {
    if (this.employeeForm.valid) {
      this.isLoading = true;
      this.employeeService.createEmployee(this.employeeForm.value).subscribe({
        next: () => {
          this.toastr.success('Employee created successfully');
          this.router.navigate(['/employees']);
        },
        error: (error) => {
          this.toastr.error(error.message || 'Failed to create employee');
          this.isLoading = false;
        }
      });
    }
  }
}
