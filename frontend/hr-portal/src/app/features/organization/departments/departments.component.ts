import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-departments',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="departments">
      <h2>Departments</h2>
      <div class="departments-grid">
        <div *ngFor="let dept of departments" class="dept-card">
          <h3>{{ dept.name }}</h3>
          <p>{{ dept.description }}</p>
          <p>Manager: {{ dept.managerName }}</p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .departments { padding: 20px; }
    .departments-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(300px, 1fr)); gap: 20px; }
    .dept-card { padding: 15px; border: 1px solid #ddd; border-radius: 8px; }
  `]
})
export class DepartmentsComponent {
  departments: any[] = [];
}
