import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-shifts',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="shifts">
      <h2>Work Shifts</h2>
      <div class="shifts-grid">
        <div *ngFor="let shift of shifts" class="shift-card">
          <h3>{{ shift.name }}</h3>
          <p>{{ shift.startTime }} - {{ shift.endTime }}</p>
          <p>{{ shift.description }}</p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .shifts { padding: 20px; }
    .shifts-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(300px, 1fr)); gap: 20px; }
    .shift-card { padding: 15px; border: 1px solid #ddd; border-radius: 8px; }
  `]
})
export class ShiftsComponent {
  shifts: any[] = [];
}
