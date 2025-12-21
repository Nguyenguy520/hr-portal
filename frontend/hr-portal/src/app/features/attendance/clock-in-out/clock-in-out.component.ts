import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-clock-in-out',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="clock-in-out">
      <h2>Clock In/Out</h2>
      <div class="clock-status">
        <p>Current Status: {{ isClocked ? 'Clocked In' : 'Clocked Out' }}</p>
        <button (click)="toggleClock()" [class]="isClocked ? 'clock-out-btn' : 'clock-in-btn'">
          {{ isClocked ? 'Clock Out' : 'Clock In' }}
        </button>
      </div>
    </div>
  `,
  styles: [`
    .clock-in-out { padding: 20px; text-align: center; }
    .clock-status { margin: 50px 0; }
    .clock-in-btn { background: #28a745; color: white; padding: 15px 30px; border: none; border-radius: 8px; font-size: 18px; }
    .clock-out-btn { background: #dc3545; color: white; padding: 15px 30px; border: none; border-radius: 8px; font-size: 18px; }
  `]
})
export class ClockInOutComponent {
  isClocked = false;

  constructor(private toastr: ToastrService) {}

  toggleClock() {
    this.isClocked = !this.isClocked;
    this.toastr.success(this.isClocked ? 'Clocked In' : 'Clocked Out');
  }
}
