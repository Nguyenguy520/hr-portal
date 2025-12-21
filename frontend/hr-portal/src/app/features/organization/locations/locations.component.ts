import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-locations',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="locations">
      <h2>Locations</h2>
      <div class="locations-grid">
        <div *ngFor="let location of locations" class="location-card">
          <h3>{{ location.name }}</h3>
          <p>{{ location.address }}</p>
          <p>{{ location.city }}, {{ location.country }}</p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .locations { padding: 20px; }
    .locations-grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(300px, 1fr)); gap: 20px; }
    .location-card { padding: 15px; border: 1px solid #ddd; border-radius: 8px; }
  `]
})
export class LocationsComponent {
  locations: any[] = [];
}
