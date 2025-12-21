import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, RouterOutlet } from '@angular/router';
import { ToolbarModule } from 'primeng/toolbar';
import { ButtonModule } from 'primeng/button';
import { RippleModule } from 'primeng/ripple';
import { AvatarModule } from 'primeng/avatar';
import { DividerModule } from 'primeng/divider';
import { BadgeModule } from 'primeng/badge';
import { ProgressSpinnerModule } from 'primeng/progressspinner';
import { AuthService } from './core/services/auth.service';
import { Router } from '@angular/router';
import { LoadingService } from './core/services/loading.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, ToolbarModule, ButtonModule, RippleModule, AvatarModule, DividerModule, BadgeModule, ProgressSpinnerModule],
  template: `
    <!-- Auth pages render without shell for a clean look -->
    <ng-container *ngIf="!isAuthRoute(); else authOnly">
    <div class="app-shell" [class.sidebar-collapsed]="sidebarCollapsed">
      <!-- Header -->
      <p-toolbar styleClass="app-toolbar">
        <div class="p-toolbar-group-start">
          <button pButton type="button" icon="pi pi-bars" class="p-button-text p-button-plain" (click)="toggleSidebar()" aria-label="Toggle menu"></button>
          <a class="brand" routerLink="/dashboard">HR Portal</a>
        </div>
        <div class="p-toolbar-group-end user-area">
          <span class="greeting" *ngIf="auth.currentUser() as u">Hi, {{ u.firstName }}</span>
          <p-avatar icon="pi pi-user" shape="circle" styleClass="ml-2 cursor-pointer" (click)="openProfile()"></p-avatar>
          <button pButton type="button" label="Logout" class="p-button-text ml-3" (click)="logout()"></button>
        </div>
      </p-toolbar>

      <!-- Sidebar navigation -->
      <aside class="sidebar">
        <nav>
          <a routerLink="/dashboard" routerLinkActive="active"><i class="pi pi-home"></i><span>Dashboard</span></a>
          <a routerLink="/employees" routerLinkActive="active"><i class="pi pi-users"></i><span>Employees</span></a>
          <a routerLink="/leave/requests" routerLinkActive="active"><i class="pi pi-calendar"></i><span>Leave Requests</span></a>
          <a routerLink="/leave/apply" routerLinkActive="active"><i class="pi pi-plus-circle"></i><span>Apply Leave</span></a>
          <a routerLink="/payroll/payslips" routerLinkActive="active"><i class="pi pi-wallet"></i><span>Payslips</span></a>
          <a routerLink="/performance/goals" routerLinkActive="active"><i class="pi pi-chart-line"></i><span>Goals</span></a>
        </nav>
      </aside>

      <!-- Main content -->
      <main class="content">
        <router-outlet></router-outlet>
      </main>

      <!-- Global Loader Overlay -->
      <div class="global-loader" *ngIf="loader.isLoading()">
        <p-progressSpinner strokeWidth="4" animationDuration="1s"></p-progressSpinner>
      </div>
    </div>
    </ng-container>
    <ng-template #authOnly>
      <router-outlet></router-outlet>
    </ng-template>
  `,
  styleUrls: ['./app.component.scss']
})
export class AppComponent {
  title = 'HR Portal';
  sidebarCollapsed = false;
  constructor(public auth: AuthService, private router: Router, public loader: LoadingService) {}
  toggleSidebar(): void { this.sidebarCollapsed = !this.sidebarCollapsed; }
  logout(): void { this.auth.logout(); }
  isAuthRoute(): boolean {
    const url = this.router.url || '';
    return url.startsWith('/auth');
  }
  openProfile(): void {
    this.router.navigate(['/account/profile']);
  }
}
