import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError, map } from 'rxjs/operators';
import { LeaveRequest, LeaveRequestCreateRequest, LeaveRequestUpdateRequest, LeaveStatus, LeaveType } from '../models';
import { API_CONFIG } from '../config/api.config';

@Injectable({
  providedIn: 'root'
})
export class LeaveRequestService {
  constructor(private http: HttpClient) { }

  getLeaveRequests(): Observable<LeaveRequest[]> {
    return this.http.get<LeaveRequest[]>(`${API_CONFIG.baseUrl}${API_CONFIG.endpoints.leaveRequests}`)
      .pipe(
        map(requests => requests.map(req => this.mapLeaveRequest(req))),
        catchError(error => {
          console.error('Error fetching leave requests:', error);
          return throwError(() => new Error('Erreur lors de la récupération des demandes de congé'));
        })
      );
  }

  getLeaveRequestById(id: number): Observable<LeaveRequest> {
    return this.http.get<LeaveRequest>(`${API_CONFIG.baseUrl}${API_CONFIG.endpoints.leaveRequests}/${id}`)
      .pipe(
        map(req => this.mapLeaveRequest(req)),
        catchError(error => {
          console.error('Error fetching leave request:', error);
          return throwError(() => new Error('Demande de congé non trouvée'));
        })
      );
  }

  getLeaveRequestsByEmployeeId(employeeId: number): Observable<LeaveRequest[]> {
    return this.http.get<LeaveRequest[]>(`${API_CONFIG.baseUrl}${API_CONFIG.endpoints.leaveRequests}/employee/${employeeId}`)
      .pipe(
        map(requests => requests.map(req => this.mapLeaveRequest(req))),
        catchError(error => {
          console.error('Error fetching employee leave requests:', error);
          return throwError(() => new Error('Erreur lors de la récupération des demandes'));
        })
      );
  }

  createLeaveRequest(requestData: LeaveRequestCreateRequest): Observable<LeaveRequest> {
    return this.http.post<LeaveRequest>(`${API_CONFIG.baseUrl}${API_CONFIG.endpoints.leaveRequests}`, requestData)
      .pipe(
        map(req => this.mapLeaveRequest(req)),
        catchError(error => {
          console.error('Error creating leave request:', error);
          const errorMessage = error.error?.message || 'Erreur lors de la création de la demande';
          return throwError(() => new Error(errorMessage));
        })
      );
  }

  updateLeaveRequest(id: number, updateData: LeaveRequestUpdateRequest): Observable<LeaveRequest> {
    return this.http.put<LeaveRequest>(`${API_CONFIG.baseUrl}${API_CONFIG.endpoints.leaveRequests}/${id}`, updateData)
      .pipe(
        map(req => this.mapLeaveRequest(req)),
        catchError(error => {
          console.error('Error updating leave request:', error);
          const errorMessage = error.error?.message || 'Erreur lors de la mise à jour de la demande';
          return throwError(() => new Error(errorMessage));
        })
      );
  }

  deleteLeaveRequest(id: number): Observable<void> {
    return this.http.delete<void>(`${API_CONFIG.baseUrl}${API_CONFIG.endpoints.leaveRequests}/${id}`)
      .pipe(
        catchError(error => {
          console.error('Error deleting leave request:', error);
          return throwError(() => new Error('Erreur lors de la suppression de la demande'));
        })
      );
  }

  private mapLeaveRequest(req: any): LeaveRequest {
    return {
      ...req,
      startDate: new Date(req.startDate),
      endDate: new Date(req.endDate),
      submittedDate: new Date(req.submittedDate),
      approvedDate: req.approvedDate ? new Date(req.approvedDate) : undefined
    };
  }
}
