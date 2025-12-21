import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface AttendanceSummaryDto {
  presentCount: number;
  totalEmployees: number;
  attendancePercentage: number; // backend may name this differently
}

@Injectable({ providedIn: 'root' })
export class AttendanceService {
  private readonly apiUrl = `${environment.apiUrl}/attendance`;
  constructor(private http: HttpClient) {}

  // Calls GET api/attendance/summary?FromDate=YYYY-MM-DD&ToDate=YYYY-MM-DD&EmployeeId=<optional>
  getTodaySummary(employeeId?: number): Observable<AttendanceSummaryDto> {
    const today = new Date();
    const date = today.toISOString().slice(0, 10); // YYYY-MM-DD
    let params = new HttpParams().set('FromDate', date).set('ToDate', date);
    if (employeeId) params = params.set('EmployeeId', employeeId);
    return this.http.get<AttendanceSummaryDto>(`${this.apiUrl}/summary`, { params });
  }
}
