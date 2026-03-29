import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { DashboardStats, Notification } from '../models';
import { API_CONFIG } from '../config/api.config';

@Injectable({
  providedIn: 'root'
})
export class DashboardService {
  constructor(private http: HttpClient) {}

  getDashboardStats(): Observable<DashboardStats> {
    return this.http.get<DashboardStats>(`${API_CONFIG.baseUrl}${API_CONFIG.endpoints.dashboard.stats}`);
  }

  getNotifications(): Observable<Notification[]> {
    return this.http.get<Notification[]>(`${API_CONFIG.baseUrl}${API_CONFIG.endpoints.dashboard.notifications}`)
      .pipe(
        map(notifications => notifications.map(notification => ({
          ...notification,
          createdAt: new Date(notification.createdAt)
        })))
      );
  }
}









