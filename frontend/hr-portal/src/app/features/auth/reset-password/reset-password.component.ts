import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-reset-password',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div class="reset-password-container">
      <form [formGroup]="resetPasswordForm" (ngSubmit)="onSubmit()">
        <h2>Reset Password</h2>
        <div class="form-group">
          <input type="password" formControlName="password" placeholder="New Password" />
        </div>
        <div class="form-group">
          <input type="password" formControlName="confirmPassword" placeholder="Confirm Password" />
        </div>
        <button type="submit" [disabled]="!resetPasswordForm.valid || isLoading">
          {{ isLoading ? 'Resetting...' : 'Reset Password' }}
        </button>
      </form>
    </div>
  `,
  styles: [`
    .reset-password-container {
      max-width: 400px;
      margin: 50px auto;
      padding: 20px;
      border: 1px solid #ddd;
      border-radius: 8px;
    }
  `]
})
export class ResetPasswordComponent {
  resetPasswordForm: FormGroup;
  isLoading = false;
  private token: string = '';
  private email: string = '';

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private route: ActivatedRoute,
    private toastr: ToastrService
  ) {
    this.resetPasswordForm = this.fb.group({
      password: ['', [Validators.required, Validators.minLength(8)]],
      confirmPassword: ['', [Validators.required]]
    });

    this.route.queryParams.subscribe(params => {
      this.token = params['token'] || '';
      this.email = params['email'] || '';
    });
  }

  onSubmit() {
    if (this.resetPasswordForm.valid) {
      this.isLoading = true;
      const request = {
        email: this.email,
        token: this.token,
        newPassword: this.resetPasswordForm.value.password
      };

      this.authService.resetPassword(request).subscribe({
        next: () => {
          this.toastr.success('Password reset successful');
          this.router.navigate(['/auth/login']);
        },
        error: (error) => {
          this.toastr.error(error.message || 'Password reset failed');
          this.isLoading = false;
        }
      });
    }
  }
}
