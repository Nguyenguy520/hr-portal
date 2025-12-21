import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface TimesheetEntry {
  id: number;
  timesheetId: number;
  date: string; // ISO string
  projectName: string;
  taskDescription: string;
  hours: number;
  isBillable: boolean;
  notes?: string | null;
}

export interface Timesheet {
  id: number;
  employeeId: number;
  employeeName: string;
  weekStartDate: string; // ISO string
  weekEndDate: string;   // ISO string
  status: string;
  totalHours: number;
  submittedDate?: string | null;
  approvedDate?: string | null;
  approvedBy?: string | null;
  rejectionComment?: string | null;
  isLocked: boolean;
  entries: TimesheetEntry[];
}

export interface CreateTimesheetRequest {
  employeeId: number;
  weekStartDate: string; // ISO date
  weekEndDate: string;   // ISO date
}

@Injectable({ providedIn: 'root' })
export class TimesheetService {
  private readonly apiUrl = `${environment.apiUrl}/timesheet`;

  constructor(private http: HttpClient) {}

  getTimesheets(params?: {
    employeeId?: number;
    fromDate?: string;
    toDate?: string;
    status?: string; // Draft|Submitted|Approved|Rejected
  }): Observable<Timesheet[]> {
    let httpParams = new HttpParams();
    if (params?.employeeId) httpParams = httpParams.set('employeeId', params.employeeId.toString());
    if (params?.fromDate) httpParams = httpParams.set('fromDate', params.fromDate);
    if (params?.toDate) httpParams = httpParams.set('toDate', params.toDate);
    if (params?.status) httpParams = httpParams.set('status', params.status);
    return this.http.get<Timesheet[]>(this.apiUrl, { params: httpParams });
  }

  getTimesheet(id: number): Observable<Timesheet> {
    return this.http.get<Timesheet>(`${this.apiUrl}/${id}`);
  }

  createTimesheet(req: CreateTimesheetRequest): Observable<number> {
    return this.http.post<number>(this.apiUrl, req);
  }

  updateTimesheet(id: number, payload: { totalHours: number; notes?: string | null }): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, { id, totalHours: payload.totalHours, notes: payload.notes ?? null });
  }

  submitTimesheet(id: number): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}/submit`, {});
  }

  approveTimesheet(id: number): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}/approve`, {});
  }

  rejectTimesheet(id: number, reason: string): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}/reject`, { id, reason });
  }
}
