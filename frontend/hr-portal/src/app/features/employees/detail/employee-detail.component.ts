import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { EmployeeService } from 'src/app/core/services/employee.service';

@Component({
  selector: 'app-employee-detail',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="employee-detail" *ngIf="employee">
      <h2>{{ employee.fullName }}</h2>
      <div class="employee-info">
        <p><strong>Email:</strong> {{ employee.email }}</p>
        <p><strong>Phone:</strong> {{ employee.phoneNumber }}</p>
        <p><strong>Department:</strong> {{ employee.departmentName }}</p>
        <p><strong>Job Title:</strong> {{ employee.jobTitleName }}</p>
        <p><strong>Status:</strong> {{ employee.status }}</p>
      </div>
    </div>
  `,
  styles: [`
    .employee-detail { padding: 20px; }
    .employee-info { margin-top: 20px; }
    .employee-info p { margin: 10px 0; }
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
      this.loadEmployee(id);
    }
  }

  loadEmployee(id: number) {
    this.employeeService.getEmployee(id).subscribe({
      next: (response) => {
        this.employee = response;
      },
      error: (error) => {
        console.error('Failed to load employee:', error);
      }
    });
  }
}
