import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface JobPosting {
  id: number;
  title: string;
  status: string; // Open, Closed
}

@Injectable({ providedIn: 'root' })
export class RecruitmentService {
  private readonly apiUrl = `${environment.apiUrl}/recruitment`;
  constructor(private http: HttpClient) {}

  getJobPostings(params?: { status?: string }): Observable<JobPosting[]> {
    let httpParams = new HttpParams();
    if (params?.status) httpParams = httpParams.set('status', params.status);
    return this.http.get<JobPosting[]>(`${this.apiUrl}/jobs`, { params: httpParams });
  }
}
