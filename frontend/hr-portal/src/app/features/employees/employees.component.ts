import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-employees',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="employees">
      <h2>Employee Management</h2>
      <div class="nav-cards">
        <a routerLink="list" class="nav-card">
          <h3>Employee List</h3>
          <p>View all employees</p>
        </a>
        <a routerLink="create" class="nav-card">
          <h3>Add Employee</h3>
          <p>Create new employee</p>
        </a>
        <a routerLink="bulk-import" class="nav-card">
          <h3>Bulk Import</h3>
          <p>Import employees from CSV</p>
        </a>
      </div>
    </div>
  `,
  styles: [`
    .employees { padding: 20px; }
    .nav-cards { display: grid; grid-template-columns: repeat(auto-fit, minmax(250px, 1fr)); gap: 20px; }
    .nav-card { padding: 20px; border: 1px solid #ddd; border-radius: 8px; text-decoration: none; color: inherit; }
    .nav-card:hover { background: #f5f5f5; }
  `]
})
export class EmployeesComponent {}
