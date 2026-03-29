import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Observable } from 'rxjs';
import { DashboardService } from '../../services';
import { DashboardStats, Notification } from '../../models';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss'
})
export class DashboardComponent implements OnInit {
  stats$!: Observable<DashboardStats>;
  notifications$!: Observable<Notification[]>;
isAdmin: any;

  constructor(private dashboardService: DashboardService) {}

  ngOnInit(): void {
    this.stats$ = this.dashboardService.getDashboardStats();
    this.notifications$ = this.dashboardService.getNotifications();
  }
}









