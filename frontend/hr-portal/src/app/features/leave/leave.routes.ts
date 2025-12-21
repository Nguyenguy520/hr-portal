import { Routes } from '@angular/router';
import { RoleGuard } from '../../core/guards/role.guard';

export const leaveRoutes: Routes = [
  {
    path: '',
    redirectTo: 'requests',
    pathMatch: 'full'
  },
  {
    path: 'requests',
    loadComponent: () => import('./leave-requests/leave-requests.component').then(m => m.LeaveRequestsComponent)
  },
  {
    path: 'apply',
    loadComponent: () => import('./apply-leave/apply-leave.component').then(m => m.ApplyLeaveComponent)
  },
  {
    path: 'balances',
    loadComponent: () => import('./leave-balances/leave-balances.component').then(m => m.LeaveBalancesComponent)
  },
  {
    path: 'approvals',
    loadComponent: () => import('./leave-approvals/leave-approvals.component').then(m => m.LeaveApprovalsComponent),
    canActivate: [RoleGuard],
    data: { requiredPermission: 'Leaves.Approve' }
  },
  {
    path: 'types',
    loadComponent: () => import('./leave-types/leave-types.component').then(m => m.LeaveTypesComponent),
    canActivate: [RoleGuard],
    data: { requiredRole: 'HR' }
  }
];
