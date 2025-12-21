import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface LeaveRequest {
  id: number;
  employeeId: number;
  employeeName: string;
  leaveTypeId: number;
  leaveTypeName: string;
  startDate: string;
  endDate: string;
  daysRequested: number;
  reason: string;
  status: string;
  rejectionComment?: string;
  approvedDate?: string;
  approvedBy?: string;
  submittedDate?: string;
  isHalfDay: boolean;
  halfDayPeriod?: string;
  createdAt: string;
}

export interface CreateLeaveRequest {
  leaveTypeId: number;
  startDate: string;
  endDate: string;
  reason: string;
  isHalfDay?: boolean;
  halfDayPeriod?: string;
}

export interface LeaveBalance {
  id: number;
  employeeId: number;
  employeeName: string;
  leaveTypeId: number;
  leaveTypeName: string;
  availableDays: number;
  accruedToDate: number;
  usedDays: number;
  carriedForwardDays: number;
  year: number;
}

export interface LeaveType {
  id: number;
  name: string;
  description?: string;
  code: string;
  isAccrued: boolean;
  defaultDays: number;
  maxDays: number;
  carryForward: boolean;
  maxCarryForwardDays: number;
  canEncash: boolean;
  maxEncashDays: number;
  requiresApproval: boolean;
  minDaysNotice: number;
  isActive: boolean;
  color?: string;
}

@Injectable({
  providedIn: 'root'
})
export class LeaveService {
  private readonly apiUrl = `${environment.apiUrl}/leave`;

  constructor(private http: HttpClient) {}

  getLeaveRequests(params?: {
    employeeId?: number;
    status?: string;
    leaveTypeId?: number;
    fromDate?: string;
    toDate?: string;
    pageNumber?: number;
    pageSize?: number;
  }): Observable<LeaveRequest[]> {
    let httpParams = new HttpParams();
    
    if (params?.employeeId) httpParams = httpParams.set('employeeId', params.employeeId.toString());
    if (params?.status) httpParams = httpParams.set('status', params.status);
    if (params?.leaveTypeId) httpParams = httpParams.set('leaveTypeId', params.leaveTypeId.toString());
    if (params?.fromDate) httpParams = httpParams.set('fromDate', params.fromDate);
    if (params?.toDate) httpParams = httpParams.set('toDate', params.toDate);
    if (params?.pageNumber) httpParams = httpParams.set('pageNumber', params.pageNumber.toString());
    if (params?.pageSize) httpParams = httpParams.set('pageSize', params.pageSize.toString());

    return this.http.get<LeaveRequest[]>(`${this.apiUrl}/requests`, { params: httpParams });
  }

  getLeaveRequest(id: number): Observable<LeaveRequest> {
    return this.http.get<LeaveRequest>(`${this.apiUrl}/requests/${id}`);
  }

  createLeaveRequest(request: CreateLeaveRequest): Observable<number> {
    return this.http.post<number>(`${this.apiUrl}/requests`, request);
  }

  updateLeaveRequest(id: number, request: CreateLeaveRequest): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/requests/${id}`, request);
  }

  submitLeaveRequest(id: number): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/requests/${id}/submit`, {});
  }

  approveLeaveRequest(id: number, comments?: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/requests/${id}/approve`, { comments });
  }

  rejectLeaveRequest(id: number, rejectionComment: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/requests/${id}/reject`, { rejectionComment });
  }

  cancelLeaveRequest(id: number): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/requests/${id}/cancel`, {});
  }

  bulkApproveLeaveRequests(requestIds: number[], comments?: string): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/requests/bulk-approve`, { requestIds, comments });
  }

  getLeaveBalances(employeeId?: number): Observable<LeaveBalance[]> {
    let httpParams = new HttpParams();
    if (employeeId) httpParams = httpParams.set('employeeId', employeeId.toString());
    
    return this.http.get<LeaveBalance[]>(`${this.apiUrl}/balances`, { params: httpParams });
  }

  recalculateLeaveBalance(employeeId: number): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/balances/recalculate/${employeeId}`, {});
  }

  exportLeaveRequestsToCsv(params?: any): Observable<Blob> {
    let httpParams = new HttpParams();
    Object.keys(params || {}).forEach(key => {
      if (params[key]) httpParams = httpParams.set(key, params[key]);
    });

    return this.http.get(`${this.apiUrl}/requests/export/csv`, { 
      params: httpParams, 
      responseType: 'blob' 
    });
  }

  getLeaveTypes(): Observable<LeaveType[]> {
    return this.http.get<LeaveType[]>(`${this.apiUrl}/types`);
  }
}
