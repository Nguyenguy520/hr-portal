import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-document-templates',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="document-templates">
      <h2>Document Templates</h2>
      <p>Document template management will be displayed here.</p>
    </div>
  `,
  styles: [`
    .document-templates { padding: 20px; }
  `]
})
export class DocumentTemplatesComponent {}
