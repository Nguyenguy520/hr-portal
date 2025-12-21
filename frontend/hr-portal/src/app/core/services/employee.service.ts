import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface Employee {
  id: number;
  employeeNumber: string;
  firstName: string;
  lastName: string;
  fullName: string;
  email: string;
  phoneNumber?: string;
  dateOfBirth: string;
  gender: string;
  maritalStatus: string;
  hireDate: string;
  status: string;
  employmentType: string;
  departmentName: string;
  jobTitleName: string;
  managerName?: string;
  locationName?: string;
  baseSalary: number;
  profilePicture?: string;
}

export interface CreateEmployeeRequest {
  employeeNumber: string;
  firstName: string;
  lastName: string;
  middleName?: string;
  email: string;
  personalEmail?: string;
  phoneNumber?: string;
  mobileNumber?: string;
  dateOfBirth: string;
  gender: string;
  maritalStatus: string;
  hireDate: string;
  employmentType: string;
  departmentId: number;
  jobTitleId: number;
  managerId?: number;
  locationId?: number;
  shiftId?: number;
  baseSalary: number;
  address?: string;
  city?: string;
  state?: string;
  postalCode?: string;
  country?: string;
  emergencyContactName?: string;
  emergencyContactPhone?: string;
  emergencyContactRelationship?: string;
}

@Injectable({
  providedIn: 'root'
})
export class EmployeeService {
  private readonly apiUrl = `${environment.apiUrl}/employees`;

  constructor(private http: HttpClient) {}

  getEmployees(params?: {
    searchTerm?: string;
    departmentId?: number;
    status?: string;
    pageNumber?: number;
    pageSize?: number;
  }): Observable<Employee[]> {
    let httpParams = new HttpParams();
    
    if (params?.searchTerm) httpParams = httpParams.set('searchTerm', params.searchTerm);
    if (params?.departmentId) httpParams = httpParams.set('departmentId', params.departmentId.toString());
    if (params?.status) httpParams = httpParams.set('status', params.status);
    if (params?.pageNumber) httpParams = httpParams.set('pageNumber', params.pageNumber.toString());
    if (params?.pageSize) httpParams = httpParams.set('pageSize', params.pageSize.toString());

    return this.http.get<Employee[]>(this.apiUrl, { params: httpParams });
  }

  getEmployee(id: number): Observable<Employee> {
    return this.http.get<Employee>(`${this.apiUrl}/${id}`);
  }

  createEmployee(employee: CreateEmployeeRequest): Observable<number> {
    return this.http.post<number>(this.apiUrl, employee);
  }

  updateEmployee(id: number, employee: CreateEmployeeRequest): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, { ...employee, id });
  }

  deleteEmployee(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  uploadProfilePicture(employeeId: number, file: File): Observable<{ profilePictureUrl: string }> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<{ profilePictureUrl: string }>(`${this.apiUrl}/${employeeId}/profile-picture`, formData);
  }

  bulkImport(file: File): Observable<any> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<any>(`${this.apiUrl}/bulk-import`, formData);
  }
}
