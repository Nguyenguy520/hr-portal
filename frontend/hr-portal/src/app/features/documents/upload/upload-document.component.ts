import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-upload-document',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="upload-document">
      <h2>Upload Document</h2>
      <p>Document upload interface will be displayed here.</p>
    </div>
  `,
  styles: [`
    .upload-document { padding: 20px; }
  `]
})
export class UploadDocumentComponent {}
