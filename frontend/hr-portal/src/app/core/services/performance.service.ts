import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface Goal {
  id: number;
  title: string;
  description: string;
  employeeId: number;
  employeeName: string;
  reviewCycleId?: number | null;
  reviewCycleName?: string | null;
  dueDate: string;
  type: string; // GoalType enum string
  status: string; // GoalStatus enum string
  priority: string; // Priority enum string
  progress?: number | null;
  createdAt: string;
}

export interface ReviewCycle {
  id: number;
  name: string;
  description?: string | null;
  startDate: string;
  endDate: string;
  status: string;
  isActive: boolean;
  createdAt: string;
}

export interface PerformanceReview {
  id: number;
  employeeId: number;
  employeeName: string;
  reviewCycleId: number;
  reviewCycleName: string;
  reviewDate: string;
  overallRating: number;
  comments: string;
  goals: string;
  achievements: string;
  createdAt: string;
}

@Injectable({ providedIn: 'root' })
export class PerformanceService {
  private readonly apiUrl = `${environment.apiUrl}/performance`;

  constructor(private http: HttpClient) {}

  // Review Cycles
  getReviewCycles(): Observable<ReviewCycle[]> {
    return this.http.get<ReviewCycle[]>(`${this.apiUrl}/cycles`);
  }

  createReviewCycle(payload: { name: string; startDate: string; endDate: string; reviewType: string }): Observable<number> {
    return this.http.post<number>(`${this.apiUrl}/cycles`, payload);
  }

  // Goals
  getGoals(params?: { employeeId?: number; reviewCycleId?: number; status?: string }): Observable<Goal[]> {
    let httpParams = new HttpParams();
    if (params?.employeeId) httpParams = httpParams.set('employeeId', params.employeeId);
    if (params?.reviewCycleId) httpParams = httpParams.set('reviewCycleId', params.reviewCycleId);
    if (params?.status) httpParams = httpParams.set('status', params.status);
    return this.http.get<Goal[]>(`${this.apiUrl}/goals`, { params: httpParams });
  }

  createGoal(payload: { title: string; description: string; employeeId: number; reviewCycleId?: number | null; dueDate: string; goalType: string; priority: string }): Observable<number> {
    return this.http.post<number>(`${this.apiUrl}/goals`, payload);
  }

  updateGoal(id: number, payload: { title: string; description: string; targetDate: string; status: string }): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/goals/${id}`, { id, ...payload });
  }

  // Performance Reviews
  getPerformanceReviews(params?: { employeeId?: number; reviewCycleId?: number; year?: number }): Observable<PerformanceReview[]> {
    let httpParams = new HttpParams();
    if (params?.employeeId) httpParams = httpParams.set('employeeId', params.employeeId);
    if (params?.reviewCycleId) httpParams = httpParams.set('reviewCycleId', params.reviewCycleId);
    if (params?.year) httpParams = httpParams.set('year', params.year);
    return this.http.get<PerformanceReview[]>(`${this.apiUrl}/reviews`, { params: httpParams });
  }

  createPerformanceReview(payload: { employeeId: number; reviewCycleId: number; reviewDate: string; overallRating: number; comments: string; goals: string; achievements: string }): Observable<number> {
    return this.http.post<number>(`${this.apiUrl}/reviews`, payload);
    }

  submitPerformanceReview(id: number, payload: { comments: string; overallRating: number }): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/reviews/${id}/submit`, { id, ...payload });
  }
}
