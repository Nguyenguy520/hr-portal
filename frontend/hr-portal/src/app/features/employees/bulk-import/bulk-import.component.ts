import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ToastrService } from 'ngx-toastr';
import { EmployeeService } from '../../../core/services/employee.service';

@Component({
  selector: 'app-bulk-import',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="bulk-import">
      <h2>Bulk Import Employees</h2>
      <div class="upload-area">
        <input type="file" #fileInput (change)="onFileSelected($event)" accept=".csv" />
        <button (click)="uploadFile()" [disabled]="!selectedFile || isUploading">
          {{ isUploading ? 'Uploading...' : 'Upload CSV' }}
        </button>
      </div>
    </div>
  `,
  styles: [`
    .bulk-import { padding: 20px; }
    .upload-area { padding: 20px; border: 2px dashed #ddd; border-radius: 8px; text-align: center; }
    input[type="file"] { margin-bottom: 15px; }
    button { padding: 10px 20px; background: #007bff; color: white; border: none; border-radius: 4px; }
  `]
})
export class BulkImportComponent {
  selectedFile: File | null = null;
  isUploading = false;

  constructor(
    private employeeService: EmployeeService,
    private toastr: ToastrService
  ) {}

  onFileSelected(event: any) {
    this.selectedFile = event.target.files[0];
  }

  uploadFile() {
    if (this.selectedFile) {
      this.isUploading = true;
      this.employeeService.bulkImport(this.selectedFile).subscribe({
        next: (response: any) => {
          this.toastr.success(`Import completed: ${response.successCount} successful, ${response.failureCount} failed`);
          this.isUploading = false;
          this.selectedFile = null;
        },
        error: (error: any) => {
          this.toastr.error(error.message || 'Import failed');
          this.isUploading = false;
        }
      });
    }
  }
}
