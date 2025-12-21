import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface PayrollCalendar {
  id: number;
  name: string;
  description: string;
  payFrequency: string;
  payDay: number;
  isActive: boolean;
  createdAt: string;
}

export interface PayRun {
  id: number;
  payRunNumber: string;
  payrollCalendarId: number;
  payrollCalendarName: string;
  payPeriodStart: string;
  payPeriodEnd: string;
  payDate: string;
  status: string;
  totalGrossPay: number;
  totalDeductions: number;
  totalNetPay: number;
  employeeCount: number;
  createdAt: string;
}

export interface Payslip {
  id: number;
  payRunId: number;
  payRunNumber: string;
  employeeId: number;
  employeeName: string;
  employeeNumber: string;
  basicSalary: number;
  allowances: number;
  overtime: number;
  grossPay: number;
  taxDeduction: number;
  socialSecurityDeduction: number;
  otherDeductions: number;
  netPay: number;
  status: string;
  payDate: string;
}

@Injectable({ providedIn: 'root' })
export class PayrollService {
  private readonly apiUrl = `${environment.apiUrl}/payroll`;

  constructor(private http: HttpClient) {}

  // Calendars
  getPayrollCalendars(): Observable<PayrollCalendar[]> {
    return this.http.get<PayrollCalendar[]>(`${this.apiUrl}/calendars`);
  }

  createPayrollCalendar(payload: { name: string; description?: string; payFrequency: string; payDay: number }): Observable<number> {
    return this.http.post<number>(`${this.apiUrl}/calendars`, payload);
  }

  // Pay Runs
  getPayRuns(params?: { payrollCalendarId?: number; year?: number }): Observable<PayRun[]> {
    let httpParams = new HttpParams();
    if (params?.payrollCalendarId) httpParams = httpParams.set('payrollCalendarId', params.payrollCalendarId);
    if (params?.year) httpParams = httpParams.set('year', params.year);
    return this.http.get<PayRun[]>(`${this.apiUrl}/runs`, { params: httpParams });
  }

  getPayRun(id: number): Observable<PayRun> {
    return this.http.get<PayRun>(`${this.apiUrl}/runs/${id}`);
  }

  createPayRun(payload: { payrollCalendarId: number; payPeriodStart: string; payPeriodEnd: string; payDate: string }): Observable<number> {
    return this.http.post<number>(`${this.apiUrl}/runs`, payload);
  }

  processPayRun(id: number): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/runs/${id}/process`, {});
  }

  approvePayRun(id: number): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/runs/${id}/approve`, {});
  }

  // Payslips
  getPayslips(params?: { employeeId?: number; payRunId?: number }): Observable<Payslip[]> {
    let httpParams = new HttpParams();
    if (params?.employeeId) httpParams = httpParams.set('employeeId', params.employeeId);
    if (params?.payRunId) httpParams = httpParams.set('payRunId', params.payRunId);
    return this.http.get<Payslip[]>(`${this.apiUrl}/payslips`, { params: httpParams });
  }

  getPayslip(id: number): Observable<Payslip> {
    return this.http.get<Payslip>(`${this.apiUrl}/payslips/${id}`);
  }

  downloadPayslipPdf(id: number): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/payslips/${id}/pdf`, { responseType: 'blob' });
  }

  emailPayslips(payload: { payRunId: number; employeeIds?: number[] }): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/payslips/email`, payload);
  }
}
