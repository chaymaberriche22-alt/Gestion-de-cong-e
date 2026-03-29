import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Observable, of } from 'rxjs';
import { map } from 'rxjs/operators';
import { LeaveRequest, LeaveStatus, LeaveType, Employee } from '../../models';
import { LeaveRequestService, EmployeeService, AuthService } from '../../services';

interface LeaveRequestWithEmployee extends LeaveRequest {
  employee?: Employee;
}

@Component({
  selector: 'app-leave-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './leave-list.html',
  styleUrl: './leave-list.scss'
})
export class LeaveListComponent implements OnInit {
  leaveRequests$!: Observable<LeaveRequestWithEmployee[]>;
  filteredRequests$!: Observable<LeaveRequestWithEmployee[]>;
  employees$!: Observable<Employee[]>;
  isAdmin = false;
  
  selectedStatus: LeaveStatus | 'ALL' = 'ALL';
  selectedEmployee: number | 'ALL' = 'ALL';
  searchTerm = '';
  
  // Exposer l'enum pour le template
  LeaveStatus = LeaveStatus;

  constructor(
    private leaveRequestService: LeaveRequestService,
    private employeeService: EmployeeService,
    private authService: AuthService
  ) {}

  ngOnInit(): void {
    this.isAdmin = this.authService.isAdmin();
    this.employees$ = this.isAdmin ? this.employeeService.getEmployees() : of([]);
    
    this.leaveRequests$ = this.leaveRequestService.getLeaveRequests().pipe(
      map(requests => 
        requests.map(request => ({
          ...request,
          employee: request.employeeName ? {
            id: request.employeeId,
            firstName: request.employeeName.split(' ')[0],
            lastName: request.employeeName.split(' ').slice(1).join(' ')
          } as Employee : undefined
        }))
      )
    );

    this.filteredRequests$ = this.leaveRequests$.pipe(
      map(requests => this.filterRequests(requests))
    );
  }

  private filterRequests(requests: LeaveRequestWithEmployee[]): LeaveRequestWithEmployee[] {
    return requests.filter(request => {
      const matchesStatus = this.selectedStatus === 'ALL' || request.status === this.selectedStatus;
      const matchesEmployee = this.selectedEmployee === 'ALL' || request.employeeId === this.selectedEmployee;
      const matchesSearch = !this.searchTerm || 
        request.employee?.firstName?.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
        request.employee?.lastName?.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
        request.reason.toLowerCase().includes(this.searchTerm.toLowerCase());
      
      return matchesStatus && matchesEmployee && matchesSearch;
    });
  }

  onStatusFilterChange(): void {
    this.filteredRequests$ = this.leaveRequests$.pipe(
      map(requests => this.filterRequests(requests))
    );
  }

  onEmployeeFilterChange(): void {
    this.filteredRequests$ = this.leaveRequests$.pipe(
      map(requests => this.filterRequests(requests))
    );
  }

  onSearchChange(): void {
    this.filteredRequests$ = this.leaveRequests$.pipe(
      map(requests => this.filterRequests(requests))
    );
  }

  updateRequestStatus(requestId: number, status: LeaveStatus, rejectionReason?: string): void {
    if (!this.isAdmin) {
      return;
    }
    const updateData: any = { status };
    if (rejectionReason) {
      updateData.rejectionReason = rejectionReason;
    }
    
    this.leaveRequestService.updateLeaveRequest(requestId, updateData).subscribe({
      next: () => {
        // Refresh the list
        this.leaveRequests$ = this.leaveRequestService.getLeaveRequests().pipe(
          map(requests => 
            requests.map(request => ({
              ...request,
              employee: request.employeeName ? {
                id: request.employeeId,
                firstName: request.employeeName.split(' ')[0],
                lastName: request.employeeName.split(' ').slice(1).join(' ')
              } as Employee : undefined
            }))
          )
        );
        this.filteredRequests$ = this.leaveRequests$.pipe(
          map(requests => this.filterRequests(requests))
        );
      },
      error: (error) => {
        console.error('Erreur lors de la mise à jour:', error);
        alert(error.message || 'Erreur lors de la mise à jour de la demande');
      }
    });
  }

  getStatusLabel(status: LeaveStatus): string {
    const labels: { [key in LeaveStatus]: string } = {
      [LeaveStatus.PENDING]: 'En attente',
      [LeaveStatus.APPROVED]: 'Approuvé',
      [LeaveStatus.REJECTED]: 'Rejeté',
      [LeaveStatus.CANCELLED]: 'Annulé'
    };
    return labels[status];
  }

  getStatusClass(status: LeaveStatus): string {
    const classes: { [key in LeaveStatus]: string } = {
      [LeaveStatus.PENDING]: 'status-pending',
      [LeaveStatus.APPROVED]: 'status-approved',
      [LeaveStatus.REJECTED]: 'status-rejected',
      [LeaveStatus.CANCELLED]: 'status-cancelled'
    };
    return classes[status];
  }

  getLeaveTypeLabel(type: LeaveType): string {
    const labels: { [key in LeaveType]: string } = {
      [LeaveType.ANNUAL]: 'Congé annuel',
      [LeaveType.SICK]: 'Congé maladie',
      [LeaveType.PERSONAL]: 'Congé personnel',
      [LeaveType.MATERNITY]: 'Congé maternité',
      [LeaveType.PATERNITY]: 'Congé paternité',
      [LeaveType.EMERGENCY]: 'Congé d\'urgence'
    };
    return labels[type];
  }

  formatDate(date: Date): string {
    return new Date(date).toLocaleDateString('fr-FR');
  }
}
