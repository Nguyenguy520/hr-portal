import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { ToastrService } from 'ngx-toastr';

import { ButtonModule } from 'primeng/button';
import { InputTextModule } from 'primeng/inputtext';
import { PasswordModule } from 'primeng/password';
import { CheckboxModule } from 'primeng/checkbox';
import { CardModule } from 'primeng/card';
import { ProgressSpinnerModule } from 'primeng/progressspinner';

import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    ButtonModule,
    InputTextModule,
    PasswordModule,
    CheckboxModule,
    CardModule,
    ProgressSpinnerModule
  ],
  template: `
    <div class="login-container">
      <div class="login-card">
        <p-card>
          <ng-template pTemplate="header">
            <div class="text-center py-3">
              <h2 class="brand-title">HR Portal</h2>
              <p class="subtitle">Sign in to your account</p>
            </div>
          </ng-template>

          <form [formGroup]="loginForm" (ngSubmit)="onSubmit()" class="p-fluid">
            <div class="field">
              <label for="email" class="field-label">Email</label>
              <div class="p-inputgroup">
                <span class="p-inputgroup-addon"><i class="pi pi-envelope"></i></span>
                <input
                  pInputText
                  id="email"
                  formControlName="email"
                  type="email"
                  placeholder="you@company.com"
                  class="w-full"
                  class="w-full p-inputtext-lg"
                />
              </div>
              <small class="p-error" *ngIf="invalid('email')">Enter a valid email</small>
            </div>

            <div class="field">
              <label for="password" class="field-label">Password</label>
              <p-password
                inputId="password"
                formControlName="password"
                placeholder="Your password"
                [toggleMask]="true"
                styleClass="w-full"
                inputStyleClass="w-full p-inputtext-lg"
                [feedback]="false"
              ></p-password>
              <small class="p-error" *ngIf="invalid('password')">Password is required</small>
            </div>

            <div class="field-checkbox remember-row">
              <p-checkbox formControlName="rememberMe" [binary]="true" inputId="rememberMe"></p-checkbox>
              <label for="rememberMe" class="ml-2">Remember me</label>
            </div>

            <p-button
              type="submit"
              label="Sign In"
              styleClass="w-full p-button-primary p-button-lg"
              [loading]="isLoading()"
              [disabled]="loginForm.invalid || isLoading()"
            ></p-button>
          </form>

          <ng-template pTemplate="footer">
            <div class="text-center pt-2">
              <a class="link" (click)="goToForgotPassword()">Forgot your password?</a>
            </div>
          </ng-template>
        </p-card>
      </div>
    </div>
  `,
  styles: [`
    .login-container {
      display: flex;
      justify-content: center;
      align-items: center;
      min-height: 100vh;
      padding: 1.25rem;
      background: radial-gradient(1000px 600px at 20% 20%, rgba(255,255,255,0.06), transparent),
                  linear-gradient(135deg, #5b7cfa 0%, #6b5bfa 50%, #8a63ea 100%);
    }

    .login-card { width: 100%; max-width: 420px; }

    :host ::ng-deep .p-card { border-radius: 12px; box-shadow: 0 10px 30px rgba(0,0,0,.12); }

    .brand-title { color: #2563eb; margin: 0; font-weight: 800; letter-spacing: .3px; }
    .subtitle { color: #6b7280; margin: .25rem 0 0; }

    .field { margin-bottom: 1rem; }
    .field-label { font-weight: 600; color: #374151; margin-bottom: .5rem; display: block; }

    .remember-row { align-items: center; margin: .5rem 0 1rem; }

    .p-inputgroup :is(.p-inputtext) { border-top-right-radius: 6px; border-bottom-right-radius: 6px; }
    .p-inputgroup-addon { background: #f3f4f6; border-top-left-radius: 6px; border-bottom-left-radius: 6px; }

    .link { color: #2563eb; cursor: pointer; text-decoration: none; }
    .link:hover { text-decoration: underline; }
  `]
})
export class LoginComponent {
  loginForm: FormGroup;
  isLoading = signal(false);
  private returnUrl: string;

  constructor(
    private fb: FormBuilder,
    private authService: AuthService,
    private router: Router,
    private route: ActivatedRoute,
    private toastr: ToastrService
  ) {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required],
      rememberMe: [false]
    });

    this.returnUrl = this.route.snapshot.queryParams['returnUrl'] || '/dashboard';
  }

  onSubmit(): void {
    if (this.loginForm.valid) {
      this.isLoading.set(true);
      
      this.authService.login(this.loginForm.value).subscribe({
        next: (response) => {
          this.toastr.success('Login successful!', 'Welcome');
          this.router.navigate([this.returnUrl]);
        },
        error: (error) => {
          this.toastr.error(error.error?.message || 'Login failed', 'Error');
        },
        complete: () => {
          this.isLoading.set(false);
        }
      });
    }
  }

  goToForgotPassword(): void {
    this.router.navigate(['/auth/forgot-password']);
  }

  // Helper used by template to display validation errors
  invalid(name: string): boolean {
    const c = this.loginForm.get(name);
    return !!c && c.invalid && (c.dirty || c.touched);
  }
}
