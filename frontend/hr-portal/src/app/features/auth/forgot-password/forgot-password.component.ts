import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-forgot-password',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div class="forgot-password-container">
      <form [formGroup]="forgotPasswordForm" (ngSubmit)="onSubmit()">
        <h2>Forgot Password</h2>
        <div class="form-group">
          <input type="email" formControlName="email" placeholder="Email" />
        </div>
        <button type="submit" [disabled]="!forgotPasswordForm.valid || isLoading">
          {{ isLoading ? 'Sending...' : 'Send Reset Link' }}
        </button>
      </form>
    </div>
  `,
  styles: [`
    .forgot-password-container {
      max-width: 400px;
      margin: 50px auto;
      padding: 20px;
      border: 1px solid #ddd;
      border-radius: 8px;
    }
  `]
})
export class ForgotPasswordComponent {
  forgotPasswordForm: FormGroup;
  isLoading = false;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private toastr: ToastrService
  ) {
    this.forgotPasswordForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]]
    });
  }

  onSubmit() {
    if (this.forgotPasswordForm.valid) {
      this.isLoading = true;
      this.authService.forgotPassword(this.forgotPasswordForm.value).subscribe({
        next: () => {
          this.toastr.success('Password reset link sent to your email');
          this.router.navigate(['/auth/login']);
        },
        error: (error) => {
          this.toastr.error(error.message || 'Failed to send reset link');
          this.isLoading = false;
        }
      });
    }
  }
}
