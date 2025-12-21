import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { EmployeeService } from '../../../core/services/employee.service';

@Component({
  selector: 'app-employee-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div class="employee-form">
      <h2>Employee Form</h2>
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
        <button type="submit" [disabled]="!employeeForm.valid">Submit</button>
      </form>
    </div>
  `,
  styles: [`
    .employee-form { padding: 20px; }
    .form-group { margin-bottom: 15px; }
    input { width: 100%; padding: 10px; border: 1px solid #ddd; border-radius: 4px; }
    button { padding: 10px 20px; background: #007bff; color: white; border: none; border-radius: 4px; }
  `]
})
export class EmployeeFormComponent {
  employeeForm: FormGroup;

  constructor(
    private fb: FormBuilder,
    private employeeService: EmployeeService,
    private router: Router,
    private toastr: ToastrService
  ) {
    this.employeeForm = this.fb.group({
      firstName: ['', [Validators.required]],
      lastName: ['', [Validators.required]],
      email: ['', [Validators.required, Validators.email]]
    });
  }

  onSubmit() {
    if (this.employeeForm.valid) {
      console.log('Form submitted');
    }
  }
}
