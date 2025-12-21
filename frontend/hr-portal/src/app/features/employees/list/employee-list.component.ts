import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { EmployeeService } from '../../../core/services/employee.service';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [CommonModule, RouterModule],
  template: `
    <div class="employee-list">
      <h2>Employees</h2>
      <div class="employees-grid">
        <div *ngFor="let employee of employees" class="employee-card">
          <h3>{{ employee.fullName }}</h3>
          <p>{{ employee.email }}</p>
          <p>{{ employee.departmentName }}</p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .employee-list { padding: 20px; }
    .employees-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(300px, 1fr)); gap: 20px; }
    .employee-card { padding: 15px; border: 1px solid #ddd; border-radius: 8px; }
  `]
})
export class EmployeeListComponent implements OnInit {
  employees: any[] = [];

  constructor(private employeeService: EmployeeService) {}

  ngOnInit() {
    this.loadEmployees();
  }

  loadEmployees() {
    this.employeeService.getEmployees().subscribe({
      next: (response) => {
        this.employees = response || [];
      },
      error: (error) => {
        console.error('Failed to load employees:', error);
      }
    });
  }
}
