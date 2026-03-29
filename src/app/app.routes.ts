import { Routes } from '@angular/router';
import { LeaveRequestComponent } from './components/leave-request/leave-request';
import { LeaveListComponent } from './components/leave-list/leave-list';
import { EmployeeManagementComponent } from './components/employee-management/employee-management';
import { HomeComponent } from './components/home/home';
import { LoginComponent } from './components/login/login';
import { RegisterComponent } from './components/register/register';
import { DashboardComponent } from './components/dashboard/dashboard';
import { authGuard, adminGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: '/home', pathMatch: 'full' },
  { path: 'home', component: HomeComponent },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  { 
    path: 'dashboard', 
    component: DashboardComponent,
    canActivate: [authGuard, adminGuard]
  },
  { 
    path: 'leave-request', 
    component: LeaveRequestComponent,
    canActivate: [authGuard]
  },
  { 
    path: 'leave-list', 
    component: LeaveListComponent,
    canActivate: [authGuard]
  },
  { 
    path: 'employees', 
    component: EmployeeManagementComponent,
    canActivate: [authGuard, adminGuard]
  },
  { path: '**', redirectTo: '/home' }
];
