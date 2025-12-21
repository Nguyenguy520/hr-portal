import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { EmployeeService } from '../../../core/services/employee.service';

@Component({
  selector: 'app-employee-detail',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="employee-detail">
      <h2>Employee Details</h2>
      <div *ngIf="employee">
        <p><strong>Name:</strong> {{employee.firstName}} {{employee.lastName}}</p>
        <p><strong>Email:</strong> {{employee.email}}</p>
        <p><strong>Department:</strong> {{employee.departmentName}}</p>
      </div>
      <div *ngIf="!employee">
        <p>Loading employee details...</p>
      </div>
    </div>
  `,
  styles: [`
    .employee-detail { padding: 20px; }
    p { margin-bottom: 10px; }
  `]
})
export class EmployeeDetailComponent implements OnInit {
  employee: any = null;

  constructor(
    private route: ActivatedRoute,
    private employeeService: EmployeeService
  ) {}

  ngOnInit() {
    const id = this.route.snapshot.params['id'];
    if (id) {
      this.employeeService.getEmployee(id).subscribe({
        next: (response: any) => {
          this.employee = response;
        },
        error: (error: any) => {
          console.error('Error loading employee:', error);
        }
      });
    }
  }
}
