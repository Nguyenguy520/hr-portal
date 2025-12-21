import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { LeaveService } from '../../../core/services/leave.service';

@Component({
  selector: 'app-create-leave',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div class="create-leave">
      <h2>Create Leave Request</h2>
      <form [formGroup]="leaveForm" (ngSubmit)="onSubmit()">
        <div class="form-group">
          <select formControlName="leaveTypeId">
            <option value="">Select Leave Type</option>
            <option *ngFor="let type of leaveTypes" [value]="type.id">{{ type.name }}</option>
          </select>
        </div>
        <div class="form-group">
          <input type="date" formControlName="startDate" />
        </div>
        <div class="form-group">
          <input type="date" formControlName="endDate" />
        </div>
        <div class="form-group">
          <textarea formControlName="reason" placeholder="Reason"></textarea>
        </div>
        <button type="submit" [disabled]="!leaveForm.valid || isLoading">
          {{ isLoading ? 'Submitting...' : 'Submit Request' }}
        </button>
      </form>
    </div>
  `,
  styles: [`
    .create-leave { padding: 20px; max-width: 600px; margin: 0 auto; }
    .form-group { margin-bottom: 15px; }
    input, select, textarea { width: 100%; padding: 10px; border: 1px solid #ddd; border-radius: 4px; }
    button { padding: 10px 20px; background: #007bff; color: white; border: none; border-radius: 4px; }
  `]
})
export class CreateLeaveComponent {
  leaveForm: FormGroup;
  isLoading = false;
  leaveTypes: any[] = [];

  constructor(
    private fb: FormBuilder,
    private leaveService: LeaveService,
    private router: Router,
    private toastr: ToastrService
  ) {
    this.leaveForm = this.fb.group({
      leaveTypeId: ['', [Validators.required]],
      startDate: ['', [Validators.required]],
      endDate: ['', [Validators.required]],
      reason: ['', [Validators.required]]
    });
  }

  ngOnInit() {
    this.loadLeaveTypes();
  }

  loadLeaveTypes() {
    this.leaveService.getLeaveTypes().subscribe({
      next: (response) => {
        this.leaveTypes = response || [];
      },
      error: (error) => {
        console.error('Failed to load leave types:', error);
      }
    });
  }

  onSubmit() {
    if (this.leaveForm.valid) {
      this.isLoading = true;
      this.leaveService.createLeaveRequest(this.leaveForm.value).subscribe({
        next: () => {
          this.toastr.success('Leave request submitted successfully');
          this.router.navigate(['/leave']);
        },
        error: (error) => {
          this.toastr.error(error.message || 'Failed to submit leave request');
          this.isLoading = false;
        }
      });
    }
  }
}
